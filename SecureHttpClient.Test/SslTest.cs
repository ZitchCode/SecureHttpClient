using System;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Devices;
using SecureHttpClient.Test.Helpers;
using Xunit;

namespace SecureHttpClient.Test
{
    public class SslTest : TestBase, IClassFixture<TestPinFixture>
    {
        private readonly TestPinFixture _fixture;

        public SslTest(TestPinFixture testFixture) : base(testFixture)
        {
            _fixture = testFixture;
        }

        [Fact]
        public async Task SslTest_ExpiredCertificate()
        {
            const string page = "https://expired.badssl.com/";
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
		}

		[Fact]
        public async Task SslTest_WrongHostCertificate()
        {
            const string page = "https://wrong.host.badssl.com/";
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        // Regression test: trusting a custom root must not disable hostname validation.
        // The local server uses a certificate issued by a throw-away CA and only valid for localhost.
        // With that CA configured as a trusted root the chain is valid, so the only remaining reason
        // to reject a request to 127.0.0.1 (same loopback server, wrong name) is the hostname.
        [Fact]
        public async Task SslTest_WrongHostCertificate_WithTrustedRoot()
        {
            await using var server = new TlsTestServer();

            SetCaCertificates(server.CertificateAuthority.RawData);

            // Control: the custom root is applied (the CA is not in the system store) and the
            // certificate matches localhost.
            await GetAsync($"https://localhost:{server.Port}/");

            // 127.0.0.1 reaches the same server, but the certificate does not cover that name.
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync($"https://127.0.0.1:{server.Port}/"));
        }

        // Regression test: on Android the trusted roots are stored in a KeyStore keyed by the
        // certificate subject DN, so two roots with the same subject used to overwrite each other.
        [Fact]
        public async Task SslTest_TrustedRootsWithSameSubject_AreBothAccepted()
        {
            await using var first = new TlsTestServer();
            await using var second = new TlsTestServer();

            SetCaCertificates(first.CertificateAuthority.RawData, second.CertificateAuthority.RawData);

            await GetAsync($"https://localhost:{first.Port}/");
            await GetAsync($"https://localhost:{second.Port}/");
        }

        // Regression test: when no X509 trust manager can be obtained for the configured roots, the
        // Android handler used to silently pass the system trust manager to OkHttp. This state is
        // not reachable through the public API, so it is forced through the private field.
        [SkippableFact]
        public async Task SslTest_MissingX509TrustManager_ThrowsOnFirstRequest()
        {
            Skip.If(DeviceInfo.Platform != DevicePlatform.Android, "Android-only trust manager fallback.");

            await using var server = new TlsTestServer();
            SetCaCertificates(server.CertificateAuthority.RawData);

#pragma warning disable IL2075 // Test-only white-box check: the field is used by the handler, this only forces a defensive state.
            var field = Handler.GetType().GetField("_x509TrustManager", BindingFlags.NonPublic | BindingFlags.Instance);
#pragma warning restore IL2075
            Skip.If(field is null, "The Android handler field is not available (trimmed or renamed).");

            field!.SetValue(Handler, null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => GetAsync($"https://localhost:{server.Port}/"));
        }

        [Fact]
        public async Task SslTest_SelfSignedCertificate()
        {
            const string page = "https://self-signed.badssl.com/";
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_UntrustedRootCertificate()
        {
            const string page = "https://untrusted-root.badssl.com/";
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_SpecificTrustedRootCertificate()
        {
            const string page = "https://untrusted-root.badssl.com/";
            var caCert = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            SetCaCertificate(caCert);
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_SpecificTrustedRootCertificate_WithWrongPin()
        {
            const string page = "https://untrusted-root.badssl.com/";
            var caCert = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            SetCaCertificate(caCert);
            AddCertificatePinner("untrusted-root.badssl.com", _fixture.PinsKo);
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_OnlyTrustSpecificRootCertificate()
        {
            const string page = "https://badssl.com"; // Has valid public cert, but not signed by our custom root
            var caCert = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            SetCaCertificate(caCert);
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_MultipleSetTrustedRoots()
        {
            const string page = "https://untrusted-root.badssl.com/";
            var rootA = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            SetCaCertificate(rootA);
            var rootB = await ResourceHelper.GetStringAsync("rsa_certificate.pem");
            SetCaCertificate(rootB);
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        // Regression test: SetTrustedRoots() with no argument must reset to the platform default roots
        // (a no-op restore), not trust nothing. Because "params" produces an empty array (not null),
        // Android used to build an empty trust store and reject every public certificate.
        [Fact]
        public async Task SslTest_ResetTrustedRoots()
        {
            // Restrict trust to a custom root, then reset it (no argument).
            var caCert = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            SetCaCertificate(caCert);
            ClearTrustedRoots();

            // With the default roots restored, a normally-trusted host must succeed.
            await GetAsync("https://sha256.badssl.com/");
        }

        // Regression test: configuring trusted roots after the handler has already sent a request
        // must not be silently ignored. Either the configuration is rejected (like the .NET handler,
        // which forbids changing properties after the first request) or it must take effect.
        [Fact]
        public async Task SslTest_TrustedRoots_AddedAfterFirstRequest_IsNotSilentlyIgnored()
        {
            // First request without custom roots: forces the platform session/client to be created.
            await GetAsync("https://sha256.badssl.com/");

            // Configure a custom trusted root only now.
            var caCert = await ResourceHelper.GetStringAsync("untrusted_root_badssl_com_certificate.pem");
            try
            {
                SetCaCertificate(caCert);
            }
            catch (InvalidOperationException)
            {
                // Rejected because the handler is already in use: acceptable.
                return;
            }

            // Otherwise the custom root must be enforced: badssl.com is not signed by it.
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync("https://badssl.com/"));
        }

        [Fact(Skip = "Mobile apps usually skip revocation checks")]
        public async Task SslTest_RevokedCertificate()
        {
            const string page = "https://revoked.badssl.com/";
            await AssertExtensions.ThrowsTrustFailureAsync(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_Sha256Certificate()
        {
            const string page = "https://sha256.badssl.com/";
            await GetAsync(page);
        }

        [Fact(Skip = "Certificate has expired, badssl.com needs to fix it.")]
        public async Task SslTest_Sha384Certificate()
        {
            const string page = "https://sha384.badssl.com/";
            await GetAsync(page);
        }

        [Fact(Skip = "Certificate has expired, badssl.com needs to fix it.")]
        public async Task SslTest_Sha512Certificate()
        {
            const string page = "https://sha512.badssl.com/";
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_Ecc256Certificate()
        {
            const string page = "https://ecc256.badssl.com/";
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_Ecc384Certificate()
        {
            const string page = "https://ecc384.badssl.com/";
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_Rsa2048Certificate()
        {
            const string page = "https://rsa2048.badssl.com/";
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_Rsa4096Certificate()
        {
            const string page = "https://rsa4096.badssl.com/";
            await GetAsync(page);
        }

        [Fact(Skip = "Certificate has expired, badssl.com need to fix it.")]
        public async Task SslTest_Rsa8192Certificate()
        {
            const string page = "https://rsa8192.badssl.com/";
            await GetAsync(page);
        }

        [Fact]
        public async Task SslTest_MissingClientCertificate()
        {
            const string page = "https://client-cert-missing.badssl.com/";
            await Assert.ThrowsAsync<HttpRequestException>(() => GetAsync(page));
        }

        [Fact]
        public async Task SslTest_ClientCertificate()
        {
            const string page = "https://client.badssl.com/";
            var clientCert = await ResourceHelper.GetBytesAsync("badssl.com-client.p12");
            const string certPass = "badssl.com";
            SetClientCertificate(clientCert, certPass);
            await GetAsync(page);
        }

        // Regression test: configuring a client certificate after the handler has already sent a
        // request must not be silently ignored. Either the configuration is rejected (like the .NET
        // handler does for pinning after the first request) or the certificate must be presented.
        [Fact]
        public async Task SslTest_ClientCertificate_AddedAfterFirstRequest_IsNotSilentlyIgnored()
        {
            // First request without a client certificate: forces the platform session/client to be created.
            // Use an unrelated host so the TLS connection is not coalesced with client.badssl.com.
            await GetAsync("https://www.howsmyssl.com/a/check");

            // Configure the client certificate only now.
            var clientCert = await ResourceHelper.GetBytesAsync("badssl.com-client.p12");
            const string certPass = "badssl.com";
            try
            {
                SetClientCertificate(clientCert, certPass);
            }
            catch (InvalidOperationException)
            {
                // Rejected because the handler is already in use: acceptable.
                return;
            }

            // Otherwise the client certificate must be presented to a server that requires it.
            await GetAsync("https://client.badssl.com/");
        }

        [Fact]
        public async Task SslTest_HowsMySsl()
        {
            var expectedTlsVersion = (DeviceInfo.Platform == DevicePlatform.Android && DeviceInfo.Version.Major < 10) ? "TLS 1.2" : "TLS 1.3";
            const string expectedRatingProbablyOkay = "Probably Okay";
            const string expectedRatingBad = "Bad";

            const string page = "https://www.howsmyssl.com/a/check";
            var result = await GetAsync(page).ReceiveString();

            var json = JsonDocument.Parse(result);
            var root = json.RootElement;
            var actualTlsVersion = root.GetProperty("tls_version").GetString();
            var actualRating = root.GetProperty("rating").GetString();
            var supportsPostQuantumKeyAgreement = root.GetProperty("post_quantum_key_agreement").GetBoolean();

            Assert.Equal(expectedTlsVersion, actualTlsVersion);

            // No other security issue should trigger a downgrade, so the rating only depends on post-quantum key agreement support.
            Assert.Empty(root.GetProperty("insecure_cipher_suites").EnumerateObject());
            Assert.False(root.GetProperty("tls_compression_supported").GetBoolean());
            Assert.False(root.GetProperty("unknown_cipher_suite_supported").GetBoolean());
            Assert.False(root.GetProperty("beast_vuln").GetBoolean());

            // HACK: since December 14, 2026, howsmyssl.com rates clients without post-quantum key agreement as "Bad"
            // instead of "Improvable". This is the case on Android and Windows for now.
            // TODO: remove the ternary once post-quantum key agreement is supported on all platforms.
            var expectedRating = supportsPostQuantumKeyAgreement ? expectedRatingProbablyOkay : expectedRatingBad;
            Assert.Equal(expectedRating, actualRating);
        }
    }
}
