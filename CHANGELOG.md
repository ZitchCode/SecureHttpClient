## 2.5.1
- dotnet sdk 11.0.101
- workload 11.0.101.2
- ios 27.3.11109
- Microsoft.Extensions.* 11.0.1
- Square.OkHttp3.Android 5.5.1
- test : SslTest_HowsMySsl expects the "Bad" rating for clients without post-quantum key agreement (howsmyssl.com policy change on 2026-12-14)
- test : Microsoft.Maui.* 11.0.20
- test : Serilog 4.4.2
- test : Serilog.Extensions.Logging 11.0.1
- test : Serilog.Sinks.Console 6.1.2
- test : Serilog.Sinks.Debug 3.0.1

## 2.5.0
- vs 18.12.0
- dotnet sdk 11.0.100
- workload 11.0.100.1
- android 37.2.31
- ios 27.2.11039
- C# 15.0
- enable runtime-async
- Microsoft.Extensions.* 11.0.0
- Microsoft.Extensions.Logging.Abstractions is in-box in .NET 11: removed the PackageReference and the NuGet dependency (NU1510)
- build: set NuspecProperties before _GetOutputItemsFromPack so Release packaging works on SDK 11
- build: SecureHttpClient.OkHttp uses TargetFramework instead of TargetFrameworks (fixes MSB4057 on referenced-project publish items)
- ios: verify the hostname against the server certificate when custom trusted roots are configured (X509Chain validates the chain only, so a certificate issued by a trusted root for another hostname was accepted)
- net: custom trusted roots now use X509ChainTrustMode.CustomRootTrust (a failed chain rebuild no longer falls back to the system trust result)
- android: fail fast when no X509 trust manager is available for the configured trusted roots (previously the system trust manager was silently passed to OkHttp)
- android: use a unique KeyStore alias for trusted roots (two roots with the same subject no longer overwrite each other)
- net/ios: match certificate pin patterns case-insensitively and canonicalize patterns to lowercase like OkHttp (a pattern such as *.Example.com used to silently disable pinning for that host)
- test : local TLS server with a wrong-hostname certificate to cover custom trusted roots
- test : Microsoft.Maui.* 11.0.10

## 2.4.14
- vs 18.11.3
- dotnet sdk 10.0.403
- workload 10.0.403
- android 36.1.118
- ios 27.1.10018
- Microsoft.Extensions.* 10.0.14
- Square.OkIO 3.18.2
- adopt the UIKit scene lifecycle, required to launch when built with the iOS 27 SDK
- test : Microsoft.Maui.* 10.0.120

## 2.4.13
- vs 18.10.3
- dotnet sdk 10.0.401
- workload 10.0.401
- ios 26.5.10318
- android/ios: fix response headers placement (general/custom headers were leaked into Content.Headers)
- android: stream decompressed responses instead of buffering the whole body in memory
- ios: replace the custom byte-array stream and async lock with System.IO.Pipelines
- ios: propagate cancellation to the NSUrlSession task and release the inflight request on error
- ios: dispose the linked cancellation token sources in the progress stream
- net/android/ios: throw when certificate pinning, trusted roots or client certificates are configured after the first request (previously silently ignored)
- android: SetTrustedRoots() with no argument resets to the system roots instead of trusting nothing
- test: retry the http/3 negotiation tests until HTTP/3 is observed (Alt-Svc is best-effort)
- net: apply the first-request guard to AddCertificatePinner and SetTrustedRoots too (the reset path was previously silently ignored)
- internal cleanup: no deferred response-stream dispose on ios, no caller request.Version mutation on net, typed headers-order request option, primitive boolean in the okhttp decompress interceptor
- ios: upload request bodies larger than 64 KB from a temporary file instead of buffering them in memory
- ios: release the NSUrlSession on dispose and initialize it thread-safely
- ios: handle missing inflight requests gracefully in the NSUrlSession delegate
- android: shut down the OkHttp client (dispatcher, pool) on dispose
- android/ios: merge duplicate request headers and use the correct separator for Cookie
- internal cleanup: guard the NTLM credential lookup, drop the dead progress write callback
- test: cover request-header merge (Cookie separator) and handler dispose
- test: keep HTTP/3 enabled in the .NET runner under AOT (Http3Support)
- Microsoft.Extensions.* 10.0.12
- test : Microsoft.Maui.* 10.0.110

## 2.4.12
- vs 18.9.1
- dotnet sdk 10.0.400
- workload 10.0.400
- ios 26.5.10315
- Microsoft.Extensions.* 10.0.11
- Square.OkHttp3.Android 5.5.0
- Square.OkIO 3.18.1
- test : Microsoft.Maui.* 10.0.100
- test : Xunit.SkippableFact 1.5.85

## 2.4.11
- vs 18.8.0
- dotnet sdk 10.0.302
- workload 10.0.302
- ios 26.5.10301
- add coding agents instructions
- fix fallback to http/1.1 on .net
- Microsoft.Extensions.* 10.0.10
- Square.OkHttp3.Android 5.4.0.1
- Square.OkIO 3.17.0.1
- Xamarin.Brotli.Dec 0.1.2.12
- test : Serilog 4.4.0

## 2.4.10
- vs 18.7.0
- dotnet sdk 10.0.301
- workload 10.0.301.1
- android 36.1.69
- Microsoft.Extensions.* 10.0.9
- Square.OkHttp3.Android 5.4.0
- test : Microsoft.Maui.* 10.0.80
- test : accept Improvable rating on non-iOS platforms in SslTest_HowsMySsl

## 2.4.9
- vs 18.6.2
- add missing configureawait(false)
- enable HTTP/3 opportunistically when supported
- Square.OkHttp3.Android 5.3.2.3

## 2.4.8
- vs 18.6.0
- dotnet sdk 10.0.300
- workload 10.0.300.2
- ios 26.5.10280
- parallelize certificate retrieval across DNS addresses in GetCertificatesAsync
- use structured logging instead of string interpolation
- warn when SetHeadersOrder is used on unsupported platforms (ios, net)
- populate response.Version via NSURLSessionTaskMetrics (HTTP/2 detection) on ios
- replace postman-echo with an in-process echo server for HttpTest_Headers, HttpTest_HeadersOrder and HttpTest_ContentLengthMismatch
- Microsoft.Extensions.* 10.0.8

## 2.4.7
- vs 18.5.2
- workload 10.0.203.1
- ios 26.4.10259
- swallow IOException in WriteTo to prevent JNI crash on android

## 2.4.6
- vs 18.5.1
- dotnet sdk 10.0.203
- android 36.1.53
- ios 26.2.10233
- enable nullable reference types
- add the possibility to check all certificates from a hostname
- Microsoft.Extensions.* 10.0.7
- Square.OkIO 3.17.0
- test : Microsoft.Maui.* 10.0.51

## 2.4.5
- vs 18.4.0
- dotnet sdk 10.0.201
- android 36.1.43
- ios 26.2.10217
- build: enable central package management (directory.packages.props)
- build: use official bindings instead of manual jar import
- build: propagate versions to nuspec
- build: centralize tfm versions
- ios: fix ios trusted roots
- fix large payload upload
- Microsoft.Extensions.* 10.0.5
- Square.OkHttp3.Android 5.3.2.2
- Square.OkIO 3.16.4.2
- Xamarin.Brotli.Dec 0.1.2.11
- test : add colors to console test runner
- test : use coreclr instead of mono
- test : Microsoft.Maui.* 10.0.50
- test : Serilog 4.3.1

## 2.4.4
- vs 18.2.1
- dotnet sdk 10.0.102
- android 36.1.12
- expose CertificateHelper methods
- Microsoft.Extensions.* 10.0.2
- Square.OkHttp3.Android 5.3.2.1
- Square.OkIO 3.16.4.1
- Xamarin.Brotli.Dec 0.1.2.10
- test : compute spki in fixture instead of hardcoding it
- test : Microsoft.Maui.* 10.0.30
- test : Xunit.SkippableFact 1.5.61

## 2.4.3
- vs 18.1.1
- ios 26.2.10191
- remove BouncyCastle.Cryptography dependency (use .net to extract spki)
- test : fix client certificate
- test : Microsoft.Maui.* 10.0.20

## 2.4.2
- vs 18.1.0
- dotnet sdk 10.0.101
- ios 26.1.10502
- Square.OkHttp3.Android 5.3.2
- Square.OkIO 3.16.4
- Microsoft.Extensions.* 10.0.1
- test : Microsoft.Maui.* 10.0.11

## 2.4.1
- vs 18.0.2
- Square.OkHttp3.Android 5.2.1
- Square.OkIO 3.16.2
- test : fix pin
- test : Serilog.Extensions.Logging 10.0.0

## 2.4.0
- vs 18.0.0
- dotnet sdk 10.0.100
- android 36.1.2
- ios 26.1.10494
- C# 14.0
- Microsoft.Extensions.Logging.Abstractions 10.0.0
- test : Microsoft.Extensions.DependencyInjection 10.0.0
- test : Microsoft.Extensions.Logging 10.0.0
- test : Microsoft.Maui.* 10.0.10

## 2.3.5
- support domain patterns in certificate pinning
- test : Microsoft.Maui.* 9.0.120
- test : Serilog.Sinks.Console 6.1.1

## 2.3.4
- vs : 17.14.17
- dotnet sdk 9.0.306
- android 35.0.105
- ios 26.0.9752
- test : fix pin
- test : Microsoft.Extensions.DependencyInjection 9.0.10
- test : Microsoft.Extensions.Logging 9.0.10
- test : Microsoft.Maui.* 9.0.111
- test : System.Text.Json 9.0.10

## 2.3.3
- drop support of old android versions
- use Square.OkHttp3.Android instead of Square.OkHttp3.JVM
- remove Square.OkHtt3.JavaNetCookieJar (incompatible with Square.OkHttp3.Android)
- fix cookies management on ios

## 2.3.2
- vs : 17.14.12
- dotnet sdk 9.0.304
- android 35.0.78
- ios 18.5.9214
- build: disable AndroidStripILAfterAOT
- BouncyCastle.Cryptography 2.6.2
- Microsoft.Extensions.Logging.Abstractions 9.0.8
- Square.OkHttp3.JVM 5.1.0.2 (replaces Square.OkHttp3)
- Square.OkHttp3.JavaNetCookieJar 5.1.0.2 (replaces Square.OkHttp3.UrlConnection)
- Square.OkIO 3.16.0
- Xamarin.Brotli.Dec 0.1.2.9 (replaces manual jar import)
- test : Microsoft.Extensions.DependencyInjection 9.0.8
- test : Microsoft.Extensions.Logging 9.0.8
- test : Microsoft.Maui.* 9.0.100
- test : Serilog 4.3.0
- test : Serilog.Extensions.Logging 9.0.2
- test : System.Text.Json 9.0.8
- test : xunit & xunit.runner.utility 2.9.3
- test : Xunit.SkippableFact 1.5.23
- test : fix tests

## 2.3.1
- set isAotCompatible=true
- test : Microsoft.Maui.* 9.0.10

## 2.3.0
- vs : 17.12.0
- dotnet sdk 9.0.100
- android 35.0.7
- ios 18.0.9617
- C# 13.0
- Microsoft.Extensions.Logging.Abstractions 9.0.0
- test : Microsoft.Extensions.DependencyInjection 9.0.0
- test : Microsoft.Extensions.Logging 9.0.0
- test : Microsoft.Maui.* 9.0.0
- test : System.Text.Json 9.0.0

## 2.2.7
- vs : 17.11.5 (dotnet sdk 8.0.403 ; android 34.0.113 ; ios 18.0.8303)
- Microsoft.Extensions.Logging.Abstractions 8.0.2
- Square.OkHttp3 4.12.0.7
- Square.OkHttp3.UrlConnection 4.12.0.7
- Square.OkIO 3.9.1.1
- kotlin-stdlib 2.0.21 (jar)
- test : Microsoft.Extensions.DependencyInjection 8.0.1
- test : Microsoft.Extensions.Logging 8.0.1
- test : Microsoft.Maui.* 8.0.93
- test : Serilog 4.1.0
- test : System.Text.Json 8.0.5
- test : xunit & xunit.runner.utility 2.9.2

## 2.2.6
- vs : 17.10.0 (dotnet sdk 8.0.300)
- android workload 34.0.95 ; ios workload 17.2.8053
- BouncyCastle.Cryptography 2.4.0
- Square.OkHttp3 4.12.0.4
- Square.OkHttp3.UrlConnection 4.12.0.4
- Square.OkIO 3.9.0
- kotlin-stdlib 2.0.0 (jar)
- test : Microsoft.Maui.* 8.0.60
- test : Serilog 4.0.0
- test : Serilog.Sinks.Console 6.0.0
- test : Serilog.Sinks.Debug 3.0.0
- test : xunit 2.8.1
- test : xunit.runner.utility 2.8.1

## 2.2.5
- vs : 17.9.3 (dotnet sdk 8.0.202 ; maui 8.0.7 ; android 34.0.52 ; ios 17.2.8004)
- Microsoft.Extensions.Logging.Abstractions 8.0.1
- test : Microsoft.Maui.* 8.0.10
- test : System.Text.Json 8.0.3

## 2.2.4
- ios 17.2
- add code of conduct
- add nuget package icon
- enable deterministic build
- generate symbols package
- update readme file
- test : fix pin

## 2.2.3
- vs : 17.9.0 (dotnet sdk 8.0.200 ; maui 8.0.6 ; android 34.0.52 ; ios 17.2.8004)
- xcode 15.2 (ios 17.2)
- BouncyCastle.Cryptography 2.3.0 (instead of Portable.BouncyCastle)
- test : fix badssl client certificate
- test : Microsoft.Maui.* 8.0.7
- test : Serilog.Sinks.Console 5.0.1
- test : System.Text.Json 8.0.2
- test : xunit 2.7.0
- test : xunit.runner.utility 2.7.0

## 2.2.2
- add brotli
- set response version on android
- fix resource not closed in android decompressinterceptor
- fix deflate in android decompressinterceptor (rfc 1950 vs 1951)
- build : add readme to nuspec
- Square.OkHttp3 4.12.0.1
- Square.OkHttp3.UrlConnection 4.12.0.1
- Square.OkIO 3.6.0.1
- test : fix pin

## 2.2.1
- Square.OkHttp3 4.12.0
- Square.OkHttp3.UrlConnection 4.12.0
- Square.OkIO 3.6.0
- test : xunit 2.6.2
- test : xunit.runner.utility 2.6.2

## 2.2.0
- vs : 17.8.0 (dotnet sdk 8.0.100 ; maui 8.0.3 ; android 34.0.43 ; ios 17.0.8478)
- dotnet sdk 8.0.100
- target net8
- C# 12.0
- android 14 (api 34)
- xcode 15.0 (ios 17.0)
- fix ios test
- Microsoft.Extensions.Logging.Abstractions 8.0.0
- Square.OkHttp3 4.11.0.3
- Square.OkHttp3.UrlConnection 4.11.0.3
- Square.OkIO 3.5.0.1
- test : fix pin
- test : Microsoft.Extensions.* 8.0.0
- test : Serilog 3.1.1
- test : Serilog.Extensions.Logging 8.0.0
- test : Serilog.Sinks.Console 5.0.0
- test : System.Text.Json 8.0.0
- test : xunit 2.6.1
- test : xunit.runner.utility 2.6.1

## 2.1.3
- vs : 17.5.4 (maui 7.0.86 ; android 33.0.46 ; ios 16.4.7054)
- dotnet sdk 7.0.302
- Square.OkHttp3 4.11.0.1
- Square.OkHttp3.UrlConnection 4.11.0.1
- Square.OkIO 3.3.0.1
- test : use httpbingo instead of httpbin
- test : Serilog.Extensions.Logging 7.0.0
- test : System.Text.Json 7.0.2

## 2.1.2
- vs : 17.5.4 (maui 7.0.81 ; android 33.0.46 ; ios 16.2.2035)
- dotnet sdk 7.0.203
- add headers order (android only)

## 2.1.1
- vs : 17.5.0 (maui 7.0.59 ; android 33.0.26 ; ios 16.2.1024)
- dotnet sdk 7.0.200
- xcode 14.2 (ios 16.2)
- test : fix pin
- test trimmode full

## 2.1.0
- vs : 17.4.3 (xamarin.vs 17.4.0.312 ; xamarin.android 13.1.0.1 ; xamarin.ios 16.1.1.27 ; maui 7.0.52/7.0.100)
- donet sdk 7.0.101
- target net7.0
- C# 11.0
- xcode 14.1 (ios 16.1)
- fix wrong architecture for ios dll in nuget
- fix tests
- Microsoft.Extensions.Logging.Abstractions 7.0.0
- test : Microsoft.Extensions.* 7.0.0
- test : System.Text.Json 7.0.1 (remove Newtonsoft.Json)

## 2.0.1
- add net6.0 target and remove net6.0-windows target in libs
- get rid of singleproject/usemaui in csproj when possible
- fix tests
- test : add again testrunner.net

## 2.0.0
- vs : 17.3.6 (xamarin.vs 17.3.0.308 ; xamarin.android 13.0.0.0 ; xamarin.ios 16.0.0.75)
- dotnet sdk 6.0.400
- xcode 14.0.1 (ios 16.0)
- migrate projects to net6.0-android31.0, net6.0-ios15.4, net6.0-windows10.0.19041.0
- kotlin-stdlib 1.6.21 (jar)
- Microsoft.Extensions.Logging.Abstractions 6.0.2
- Square.OkHttp3 4.9.3.2
- Square.OkHttp3.UrlConnection 4.9.3.2
- Square.OkIO 2.10.0.5
- build : use nuspec file instead of NuGetizer
- test : migrate testrunner to maui single project
- test : fix pins
- test : add spkifingerprint tests
- test : Shiny.Xunit.Runners.Maui 1.0.0
- test : Serilog.Sinks.Xamarin 1.0.0
- test : xunit 2.4.2

## 1.18.8
- vs : 17.3.6 (xamarin.vs 17.3.0.308 ; xamarin.android 13.0.0.0 ; xamarin.ios 16.0.0.75)
- xcode 14.0.1 (ios 16.0)
- dotnet sdk 6.0.400
- Microsoft.Extensions.* 6.0.2
- kotlin-stdlib 1.6.21 (jar)
- Square.OkHttp3 4.9.3.2
- Square.OkHttp3.UrlConnection 4.9.3.2
- Square.OkIO 2.10.0.5
- fix proguard.cfg
- build : NuGetizer 0.9.0
- test : fix pin
- test : Serilog 2.12.0
- test : Serilog.Sinks.Console 4.1.0
- test : Serilog.Sinks.Xamarin 1.0.0
- test : Xamarin.Forms 5.0.0.2515
- test : xunit 2.4.1
- test : xunit.runner.utility 2.4.2

## 1.18.7
- vs : 17.2.4 (xamarin.vs 17.2.0.177 ; xamarin.android 12.3.3.3 ; xamarin.ios 15.10.0.5)
- xcode 13.4.1 (ios 15.5)
- android 12L (api 32)
- dotnet sdk 6.0.300
- MSBuild.Sdk.Extras 3.0.44
- fix certificate pins in tests
- Square.OkHttp3 4.9.3.1
- Square.OkHttp3.UrlConnection 4.9.3.1
- Square.OkIO 2.10.0.4
- build : NuGetizer 0.8.0
- test : Serilog 2.11.0
- test : Xamarin.Essentials 1.7.3
- test : Xamarin.Forms 5.0.0.2478

## 1.18.6
- vs : 17.1.1 (xamarin.vs 17.1.0.309 ; xamarin.android 12.2.0.4 ; xamarin.ios 15.6.0.3)
- dotnet sdk 6.0.200
- xcode 13.2 (ios 15.2)
- Microsoft.Extensions.* 6.0.1
- fix nuget/project references in release/debug configurations (get rid of bait and switch)
- fix tests
- SquareUp.OkHttp3 4.9.3
- SquareUp.OkHttp3.UrlConnection 4.9.3
- test : Serilog.Sinks.Console 4.0.1
- test : Xamarin.Essentials 1.7.1
- test : Xamarin.Forms 5.0.0.2337

## 1.18.5
- vs : 17.0.0 (xamarin.vs 17.0.0.336 ; xamarin.android 12.1.0.5 ; xamarin.ios 15.0.0.18)
- dotnet sdk 6.0.100
- build : centralize securehttpclient nuget version in directory.build.targets
- C# 10.0
- Microsoft.Extensions.* 6.0.0
- Portable.BouncyCastle 1.9.0
- SquareUp.OkHttp3 4.9.2
- SquareUp.OkHttp3.UrlConnection 4.9.2
- test : Serilog.Extensions.Logging 3.1.0
- test : Xamarin.Forms 5.0.0.2196
- test : .net6

## 1.18.4
- vs : 17.0.0-rc (xamarin.vs 17.0.0.315 ; xamarin.android 12.1.0.4 ; xamarin.ios 15.0.0.8)
- xcode 13.0 (ios 15.0)
- android 12 (api 31)
- dotnet sdk 5.0.400
- fix java unhandled exceptions on android by porting DecompressInterceptor c# code to java
- build : NuGetizer 0.7.5
- test : Microsoft.Extensions.DependencyInjection 5.0.2
- test : Serilog.Sinks.Console 4.0.0
- test : Xamarin.Essentials 1.7.0
- test : Xamarin.Forms 5.0.0.2125

## 1.18.3
- use official square bindings instead of forked ones
- remove android's sslsocketfactory code that is not used anymore

## 1.18.2
- vs : 16.10.0 (xamarin.vs 16.10.000.228 ; xamarin.android 11.3.0.1 ; xamarin.ios 14.20.0.1)
- dotnet sdk 5.0.300
- xcode 12.5 (ios 14.5)
- test : fix pin
- test : Newtonsoft.Json 13.0.1
- test : Xamarin.Kotlin.StdLib 1.5.0.1
- build : use nugetizer 0.7.0 and get rid of manually updated .nuspec file

## 1.18.1
- vs : 16.8.6 (xamarin.vs 16.8.000.262 ; xamarin.android 11.1.0.26 ; xamarin.ios 14.10.0.4)
- iOS: import full certificate chain instead of only the last one
- Portable.BouncyCastle 1.8.10

## 1.18.0
- fix support for AllowAutoRedirect=false (was missing on android)
- fix support for UseCookies=false (was missing on android and ios)
- fix support for UseProxy=false (was missing on android and ios)
- fix error on android and ios when get request has an empty body
- fix parsing of set-cookie header with folding on ios
- ios now supports both system's proxy and httpclienthandler's proxy
- test : Xamarin.Forms 5.0.0.2012

## 1.17.5
- vs : 16.8.5 (xamarin.vs 16.8.000.262 ; xamarin.android 11.1.0.26 ; xamarin.ios 14.10.0.4)
- xcode 12.4 (ios 14.4)
- Microsoft.Extensions.* 5.0.x

## 1.17.4
- fix nuspec

## 1.17.3
- remove duplicate code
- Xamarin.SquareUp.OkHttp3 4.9.1
- Xamarin.SquareUp.OkHttp3.UrlConnection 4.9.1
- test : fix pin

## 1.17.2
- add buildTransitive for nuget targets
- test : Xamarin.Essentials 1.6.1
- test : Xamarin.Forms 5.0.0.1931

## 1.17.1
- improve handling of timeout and unknownhost exceptions on android
- Xamarin.SquareUp.Okio 2.10.0

## 1.17.0
- vs : 16.8.4 (xamarin.vs 16.8.000.261 ; xamarin.android 11.1.0.26 ; xamarin.ios 14.8.0.3)
- Portable.BouncyCastle 1.8.9
- netstandard2.1
- compute spki without bouncycastle thanks to netstandard2.1 on .net
- C# 9.0
- dotnet sdk 5.0.101
- xcode 12.3 (ios 14.3)
- Microsoft.Extensions.* 3.1.11
- MSBuild.Sdk.Extras 3.0.23
- test : remove UWP project
- test : netcoreapp5.0
- test : Xamarin.Kotlin.StdLib 1.4.20
- test : Xamarin.Essentials 1.6.0
- test : Xamarin.Forms 5.0.0.1874

## 1.16.1
- vs : 16.8.3 (xamarin.vs 16.8.000.260 ; xamarin.android 11.1.0.17 ; xamarin.ios 14.6.0.15)
- xcode 12.2 (ios 14.2)
- MSBuild.Sdk.Extras 3.0.22
- test : Microsoft.NETCore.UniversalWindowsPlatform 6.2.11

## 1.16.0
- android now supports both system's proxy and httpclienthandler's proxy
- fix decompression (deflate and gzip) on android
- get rid of specific code for android version < 21
- test : add android network security config in order to trust user ca and simplify http traffic inspection

## 1.15.0
- vs : 16.8.0 (xamarin.vs 16.8.000.255 ; xamarin.android 11.1.0.17 ; xamarin.ios 14.4.1.3)
- fix msbuild warnings (ignore VSX1000 warning ; use license instead of licenseUrl in nuspec)
- Microsoft.Extensions.Logging.Abstractions 3.1.10
- Xamarin.SquareUp.OkHttp3 4.9.0
- Xamarin.SquareUp.OkHttp3.UrlConnection 4.9.0
- Xamarin.SquareUp.Okio 2.9.0
- android 11
- xcode 12.1 & ios 14.1
- test : Xamarin.Kotlin.StdLib 1.3.61
- test : remove Flurl
- test : netcoreapp3.1
- test : Microsoft.Extensions.DependencyInjection 3.1.10
- test : Microsoft.Extensions.Logging 3.1.10
- test : Xamarin.Forms 4.8.0.1687

## 1.14.1
- vs : 16.7.6 (xamarin.vs 16.7.000.456 ; xamarin.android 11.0.2.0 ; xamarin.ios 14.00.0.0)
- .net core sdk 3.1.400
- ios : xcode 12.0 (ios 14.0)
- fix tests
- MSBuild.Sdk.Extras 2.1.2
- Microsoft.Extensions.Logging.Abstractions 3.1.9
- Portable.BouncyCastle 1.8.8
- test : Xamarin.Essentials 1.5.3.2
- test : Xamarin.Forms 4.8.0.1534
- test : Xunit.SkippableFact 1.4.13
- test : Microsoft.Extensions.DependencyInjection 3.1.9
- test : Microsoft.Extensions.Logging 3.1.9
- test : Serilog 2.10.0
- test : reference nuget only in release

## 1.14.0
- vs : 16.6.0 preview 4.0 (xamarin.vs 16.6.000.1052 ; xamarin.android 10.3.0.74 ; xamarin.ios 13.18.1.31)
- make logger mandatory (required for DI scenario)
- test : add UWP test runner
- test : add test fixture
- test : Xamarin.Essentials 1.5.3.1
- test : Xamarin.Forms 4.6.0.726
- test : Xunit.SkippableFact 1.4.8
- test : Serilog.Sinks.Xamarin 0.2.0.64
- test : Microsoft.Extensions.DependencyInjection 3.1.3

## 1.13.7
- vs : 16.6.0 preview 2.1 (xamarin.vs 16.6.000.984 ; xamarin.android 10.3.0.33 ; xamarin.ios 13.18.0.22)
- .net core sdk 3.0.200
- add tests for ecc certificates
- Microsoft.Extensions.Logging.Abstractions 3.1.3
- Portable.BouncyCastle 1.8.6.7
- test : Xamarin.Essentials 1.5.2
- test : Xamarin.Forms 4.5.0.617

## 1.13.6
- vs : 16.5.0 preview 4.0 (xamarin.vs 16.5.000.468 ; xamarin.android 10.2.0.99 ; xamarin.ios 13.14.1.38)
- Microsoft.Extensions.Logging.Abstractions 3.1.2
- Portable.BouncyCastle 1.8.6
- test : Xamarin.Essentials 1.5.0
- test : Xamarin.Forms 4.5.0.356

## 1.13.5
- fix nuspec

## 1.13.4
- vs : 16.5.0 preview 2.0 (xamarin.vs 16.5.000.400 ; xamarin.android 10.2.0.84 ; xamarin.ios 13.14.1.17)
- C# 8.0
- Microsoft.Extensions.Logging.Abstractions 3.1.1
- test : Xamarin.Forms 4.3.0.991640

## 1.13.3
- vs : 16.5.0 preview 1.0 (xamarin.vs 16.5.000.307 ; xamarin.android 10.2.0.16 ; xamarin.ios 13.14.0.6)
- test : Xamarin.Forms 4.4.0.991265
- add proguard.cfg to nuget package

## 1.13.2
- vs : 16.3.10 (xamarin.vs 16.3.0.281 ; xamarin.android 10.0.6.2 ; xamarin.ios 13.6.0.12)
- Microsoft.Extensions.Logging.Abstractions 3.1.0
- Portable.BouncyCastle 1.8.5.2
- test : Newtonsoft.Json 12.0.3
- test : Xamarin.Forms 4.3.0.991211
- test : move certs to resources
- test : add http2 check

## 1.13.1
- fix exception mess
- test project cleanup
- test : Xunit.SkippableFact 1.3.12
- test : Xamarin.Essentials 1.3.1
- test : Xamarin.Forms 4.3.0.908675
- test : Flurl.Http 2.4.2

## 1.13.0
- vs : 16.3.6 (xamarin.vs 16.3.0.277 ; xamarin.android 10.0.3.0 ; xamarin.ios 13.4.0.2)
- .net core sdk 3.0.100
- MSBuild.Sdk.Extras 2.0.54
- add build files to solution
- portable pdb
- test on android 10 and ios 13
- netcoreapp3.0
- fix pin in tests
- fix expected tls version in tests
- Serilog 2.9.0
- Serilog.Sinks.Xamarin 0.1.37
- Serilog.Extensions.Logging 3.0.1
- Microsoft.Extensions.Logging.Abstractions 3.0.0
- Square.OkHttp3 3.14.4
- Square.Okio 1.17.4
- Square.OkHttp3.UrlConnection 3.12.3
- removed Karamunting.Square.*

## 1.12.4
- finally fixing properly the redirect uri bug on android

## 1.12.3
- fix missing data in reponse's last request for android

## 1.12.2
- vs : 16.2.0 preview 3.0 (xamarin.vs 16.2.0.81 ; xamarin.android 9.4.0.34 ; xamarin.ios 12.14.0.93)
- android: make sure the request url in the response corresponds to the last redirect url
- MSBuild.Sdk.Extras 2.0.29

## 1.12.1
- vs : 16.2.0 preview 2.0 (xamarin.vs 16.2.0.61 ; xamarin.android 9.4.0.17 ; xamarin.ios 12.14.0.83)
- .net core sdk 2.1.700
- Karamunting.Android.Square.OkHttp 3.14.2
- Karamunting.Android.Square.Okio 1.17.4
- Karamunting.Square.OkHttp3.UrlConnection 3.14.2
- Newtonsoft.Json 12.0.2
- Serilog.Extensions.Logging 2.0.4

## 1.12.0
- vs 2019 : 16.0.0 preview 4.3 (xamarin.vs 16.0.0.513 ; xamarin.android 9.2.0.5 ; xamarin.ios 12.6.0.23 ; vs for mac 8.0 build 2931)
- global.json dotnet sdk 2.1.602
- MSBuild.Sdk.Extras 1.6.68
- Portable.BouncyCastle 1.8.5
- Serilog 2.8.0
- Newtonsoft.Json 12.0.1
- Microsoft.Extensions.Logging.Abstractions 2.2.0
- xunit 2.4.1
- xunit.runner.utility 2.4.1
- xunit.runner.devices 2.5.25
- fix certificate pin in tests
- Karamunting.Android.Square.OkHttp 3.14.0
- Karamunting.Android.Square.Okio 1.17.3
- Karamunting.Square.OkHttp3.UrlConnection 3.14.0
- min Android version 21 (for okhttp 3.13.0)
- clean android test csproj ; use d8

## 1.11.0
- xamarin : 15.8.5 (xamarin.vs 4.11.0.776 ; xamarin.android 9.0.0.19 ; xamarin.ios 12.0.0.15 ; vs for mac 7.6.8.38)
- MSBuild.Sdk.Extras 1.6.55
- Portable.BouncyCastle 1.8.3
- xunit 2.4.0
- add global.json for .net sdk version 2.1.402
- support Android 9.0 and iOS 12
- use JavaNetCookieJar from OkHttp3.UrlConnection

## 1.10.0
- fix android Set-Cookie header issue (#7)
- ios : xcode 9.4.1 (ios 11.4)
- abstract client certificates into certificate providers (#6)

## 1.9.0
- xamarin : 15.7.3 (xamarin.vs 4.10.10.1 ; xamarin.android 8.3.3.2 ; xamarin.ios 11.12.0.4 ; mono 5.10.1.57 ; vs for mac 7.5.2.40)
- add support for setting custom Root CAs
- Portable.BouncyCastle 1.8.2

## 1.8.0
- xamarin : 15.7.2 (xamarin.vs 4.10.0.448 ; xamarin.android 8.3.0.19 ; xamarin.ios 11.10.1.178 ; mono 5.10.1.47 ; vs for mac 7.5.1.22)
- fix certificatepinner test
- better logging with ILogger (and Serilog in test runners)
- use multi-targeting for source project
- use default debugtype (portable) as it's now supported by xamarin
- simplify nuget pack
- add xmldoc

## 1.7.0
- add support for client certificates (by gtbX)
- xamarin : 15.6.5 servicing release (xamarin.vs 4.9.0.753 ; xamarin.android 8.2.0.16 ; xamarin.ios 11.9.1.24 ; mono 5.8.1.0 ; vs for mac 7.4.2.12)
- Portable.BouncyCastle 1.8.1.4
- Newtonsoft.Json 11.0.2
- support Android 8.1
- android : build-tools 27.0.3, platform-tools 27.0.1
- ios : xcode 9.3
- netstandard 2.0 ; clean csproj ; fix warnings
- fix certificatepinner test
- xUnit 2.3.1
- Square.OkHttp3 3.8.1 ; Square.OkIO 1.13.0

## 1.6.0
- xamarin : 15.4 stable (xamarin.vs 4.7.10.22 ; xamarin.android 8.0.0.33 ; xamarin.ios 11.2.0.8 ; mono 5.4.0.201)
- android : build-tools 26.0.2, platform-tools 26.0.1
- support Android 8.0
- support iOS 11
- fix pin change in certificate test

## 1.5.1
- security fix for iOS
- fix android certificate pinner when adding several hostnames
- change architecture for iOS
- more certificatePinner tests

## 1.5.0
- several bug fixes
- simplify version management
- migration for VS2017 & VS For Mac
- xamarin : xamarin 4.5.0.486 ; xamarin.android 7.3.1.2 ; xamarin.ios 10.10.0.37 ; mono 5.0.1
- android : build-tools 26, platform-tools 26
- Portable.BouncyCastle 1.8.1.2
- Newtonsoft.Json 10.0.3
- xunit 2.2.0
- Square.OkHttp3 3.5.0 ; Square.OkIO 1.11.0
- support Android 7.1

## 1.4.2
- netstandard 1.6.1
- netcoreapp 1.1.0
- system.net.requests 4.3.0
- fix iOS projects order (xamarin bug #44887)

## 1.4.1
- test : fix delete cookie test
- android : better implementation of cookiejar

## 1.4.0
- xamarin : upgrade to cycle 8 sr1 stable (xamarin.vs 4.2.1.60 ; xamarin.android 7.0.2.37 ; xamarin.ios 10.2.1.5 ; mono 4.6.2.7)
- test : add delete cookie test
- test : fix pin in ssl test following certificate change
- android : fix delete cookie

## 1.3.0
- xamarin : upgrade to cycle 8 sr0 stable update (xamarin.vs 4.2.0.703 ; xamarin.android 7.0.1.3 ; xamarin.ios 10.0.1.10 ; mono 4.6.1.5)
- rename project : NativeHttpClient -> SecureHttpClientHandler
- iOS / portable : certificate pinner is not static anymore
- test : fix certificate pinner tests
- test : autostart
- get rid of proxy
- Square.OkIO 1.10.0
- Square.OkHttp3 3.4.1.1
- Microsoft.NETCore.App 1.0.1

## 1.2.3
- build : modify test csproj to delete nuget.props file after build
- test : add http tests

## 1.2.2
- add certificatePinning project (for iOS and netstandard)
- iOS : add certificate pinning

## 1.2.1
- xamarin : upgrade to cycle 8 sr0 beta (xamarin.vs 4.2.0.688 ; xamarin.android 7.0.1.0 ; xamarin.ios 10.0.1.5 ; mono 4.6.0.251)
- xamarin : upgrade to cycle 8 sr0 stable (xamarin.vs 4.2.0.695 ; xamarin.android 7.0.1.2 ; xamarin.ios 10.0.1.8 ; mono 4.6.1.3)
- test : now accepts improvable tls1.2 (required for ios)

## 1.2.0
- xamarin : upgrade to cycle 8 stable (xamarin.vs 4.2.0.680 ; xamarin.android 7.0.0.18 ; xamarin.ios 10.0.0.6 ; mono 4.6.0.245)
- add iOS projects and update nuget script
- iOs implementation using NSUrlSessionHandler, but no certificate pinning for the moment

## 1.1.5
- generate versions automatically from version file

## 1.1.4
- xamarin : upgrade to cycle 8 beta pre3 (xamarin.vs 4.2.0.628 ; xamarin.android 7.0.0.3 ; mono 4.6.0.182)
- android : support android N (7.0)

## 1.1.3
- android : remove one useless dependency
- merge assemblies before packing nuget

## 1.1.2
- clean android resources

## 1.1.1
- remove pdb and mdb from nuget

## 1.1.0
- remove useless bait dll and use directly the portable versionning
- do not expose some public classes (thanks to internalsvisibleto)

## 1.0.5
- bait and switch : add abstractions dll
- clean nuget pack

## 1.0.4
- clean some references, force Square.OkIO 1.9.0
- implement bait and switch trick more properly with abstract dll

## 1.0.3
- add proxy (on supported platforms)

## 1.0.2
- webexception in case of trust failure

## 1.0.1
- re-add debug logs
- change nativemessagehandler constructors

## 1.0.0
- new project name : NativeHttpClient
- android : get rid of useless options (progressstreamcontent ; throwoncaptive ; disablecaching)
- android : use okhttp's certificatepinner and get rid of dirty legacy code
- portable : add certificate pinner

## 0.3.4.1
- use OkHttp 3.4.1
- fix concurrency issue with cookie manager
- increase timeout to 100s

## 0.3.1.2
- merge tests in common dll
- get rid of servicepointmanager
- cleaning

## 0.2.7.5
- support Tls1.2 on android <5.0
- validate certificates properly using subjectAltNames (for zesto)
- use OkHttp 2.7.5
- cleaning
