# Clean-pull build on a second computer

Date: **2026-12-29**. Verification performed on another computer; evidence and hardware details were supplied by Ilay.

| Item | Result |
| --- | --- |
| Repository | Mtxilay/HellRun |
| Branch and commit | `milestone-9` at `5333f7e29efbf8d0068bd6625e6a3944e2505181` |
| Second machine | ASUS custom **desktop**, motherboard TUF GAMING B550M-PLUS (WI-FI), as identified in the supplied report |
| Operating system | Windows 10 Pro, build 19045 |
| Unity | `6000.6.7f1` (`b22767f04f04`), with Android Build Support, SDK, NDK and OpenJDK |
| Checkout | Fresh clone into `HellRun-clean`, with the Unity project inside `HellRun/` |
| Google Mobile Ads | OpenUPM package `com.google.ads.mobile` 11.8.0 |
| External Dependency Manager | 2.1.1 |
| Package resolution and C# compilation | Succeeded; no `error CS` diagnostics; batch mode exited with code 0 |
| Android APK build | Succeeded; **0 errors, 25 warnings** |
| Enabled scenes | BootStrap, Home and Level |
| BuildPipeline duration | **13 minutes 32.12 seconds** |
| APK | `HellRun-milestone-9.apk`; file size reported as **102,004,815 bytes** |

## Evidence

- [Clean package resolution and compilation log](phase3-resolve-compile.log.txt)
- [Android APK build log](phase4-android-build.log.txt)

The build log includes:

```text
[CleanVerifyBuild] Result: Succeeded | TotalSize: 1219106987 bytes | TotalTime: 00:13:32.1157467 | Errors: 0 | Warnings: 25
```

`TotalSize` above is Unity's BuildReport value. The APK's filesystem size is taken from the supplied verification report, not that log field; the second computer's APK was not supplied here.

The second-machine report states that a temporary Editor build helper invoked BuildPipeline.BuildPlayer and was removed afterward. No tracked project source fixes were needed. Its existing Unity/Android installation and machine-level certificate trust configuration were reused. Non-fatal messages included Android SDK source-list download warnings.

The assignment uses the wording "second laptop". The supplied report identifies a desktop; this evidence demonstrates a clean build on a second computer and does not describe it as a laptop.

## Published log handling

The original logs remain in the supplied files. Before copying them into this public repository, lines matching credential/session indicators were replaced with `[REDACTED: credential/session-related log line]`. Build outcomes were preserved. Redacted line counts: Phase 3, 3; Phase 4, 10.
