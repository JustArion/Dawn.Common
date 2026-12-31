# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Development]
- `StandardLaunchArgs` is more generic with constructor parameters passed to it
    - From `string[]` to `IReadOnlyList<string>`
- Split nullable & plain generic `IObservable` extensions

## [1.0.12] / 2026-12-27
- Fix: Some argument values could be cut off if the argument name was used in the value
- Moved `SingeInstanceApplication.Ensure` from `Dawn.Common.Windows.Desktop` to `Dawn.Common` making XPLAT compatible
- Fix: `Process.ParentId` and `Process.FilePath` extensions had caching issues 
- `ClassNameEnricher.Enrich` doesn't produce trim warnings anymore

## [1.0.11] / 2026-12-26
- Added `NotNull` as an `IObservable<T>` extension
- `IObservable<T>` extensions now respect nullability
- `Task<T>` extensions now respect nullability
- Remove the dependency on `WindowsForms` in `Dawn.Common` on Windows

## [1.0.10] / 2026-12-22
- Add Deduplication Log Filter.
- RiotContextMenu updated to latest from [remote](https://github.com/JustArion/RiotTrayContextTheme/) which addressed some spacing issues.
- Added an async IO `FileLock` 
- Added `GetCommandLine` extension to the `Process` class
- Added static method usages for `SingleInstanceApplication` above WPF
- Added `ObservableCollection<T>` extensions for `ItemsAdded` and `ItemsRemoved`
- Added QoL extension for WinForms' `ToolStripItemCollection`'s `Add` method
- Expanded `ITaskSchedulerService` to include `RunsOnStartup` and `UpdateArguments`

## [1.0.9] / 2026-12-10
- Fixed `ProcessBinding` not binding to elevated process when unelevated
- Added `Console.Refresh` for refreshing handles. The CLR's console handles can be misaligned with the actual console handles. This allows for a refresh
- `StandardLaunchArgs` is no longer abstract and can be instantiated normally.
- Added `LaunchArgumentEnricher` adding Command Line Arguments to log entries in SEQ.
- Added `ProcessId` as a property for log entries in SEQ.
- On `ProcessBind` failure, invokes the `onExit` callback
- `SafeHProcess.ProcessBasicInformation` now returns a `Result<ProcessBasicInformation>`
- Added a few more `SafeHProcess` extensions (`ParentId`, `Is32BitProcess`)
- `Console.Attach` now takes in an optional parameter (Default: `true`) to allow attaches to be refreshed when `Console.Refresh` is called

## [1.0.8] / 2026-12-06
- Added an option on `PerformanceMonitor` to differentiate between Warmed Up methods (JITTED)
- Added more `Catch` extensions to `Task` and `Task<T>`

## [1.0.7] / 2026-11-27
- Made Perf log only in MS to allow for filtering based on duration
- Added  Observable extensions that catch exceptions
- Fixed `ProcessBinding` throwing an error on BoundProcess exit

## [1.0.6] / 2026-11-23
- Added the [RiotTrayContextTheme](https://github.com/JustArion/RiotTrayContextTheme) to the repo
- Added perf logging via attribute with `Perf` with FodyWeavers
- Added a `Catch` extension to `Task<T>`
- Added loading environment variables from `.env` files and returning what was added
- Added `.NET 11` Union support to `Result<T>` types
- Allow console logs to be toggled via `AddCommon`
- Bumped to `.NET 11`
- Process Binding now allows for callbacks instead of purely exiting when the bound process exits
- Console logging can now be disabled

## [1.0.3] / 2026-10-02
- Added `FromLastError` extension to `Result` class in `Dawn.Common.Windows`
- Added extensions to `nint` and `nuint` for adding with various offset types
- Added extensions to `SafeMemoryMappedfViewHandle` to read unmanaged types easier
- Made `Result<T>` implement `IAsyncDisposable` and `IDisposable` and disposes if the underlying type matches the interface
- Added Win32 Icon utils
- Added `UpdatePath` method to the `ITaskSchedulerService`

## [1.0.2] / 2026-09-18
- Added `ProcessBinding` API

## [1.0.1] / 2026-09-18
- Added overload `LoggerConfiguration.AddCommon(CommonLoggingOptions, DirectoryInfo)`
- `LoggerConfiguration.AddCommon` now uses the CurrentDirectory over the BaseDirectory.
- `Dawn.Common.Windows`' "Static" class is now an extension on-top of the `Dawn.Common`'s "Static" class

## [1.0.0] / 2026-09-18
- Initial Release

[Development]: https://github.com/JustArion/Dawn.Common/compare/1.0.12...HEAD
[1.0.12]: https://github.com/JustArion/Dawn.Common/compare/1.0.11...1.0.12
[1.0.11]: https://github.com/JustArion/Dawn.Common/compare/1.0.10...1.0.11
[1.0.10]: https://github.com/JustArion/Dawn.Common/compare/1.0.9...1.0.10
[1.0.9]: https://github.com/JustArion/Dawn.Common/compare/1.0.8...1.0.9
[1.0.8]: https://github.com/JustArion/Dawn.Common/compare/1.0.7...1.0.8
[1.0.7]: https://github.com/JustArion/Dawn.Common/compare/1.0.6...1.0.7
[1.0.6]: https://github.com/JustArion/Dawn.Common/compare/1.0.3...1.0.6
[1.0.3]: https://github.com/JustArion/Dawn.Common/compare/1.0.2...1.0.3
[1.0.2]: https://github.com/JustArion/Dawn.Common/compare/1.0.1...1.0.2
[1.0.1]: https://github.com/JustArion/Dawn.Common/compare/1.0.0...1.0.1
[1.0.0]: https://github.com/JustArion/Dawn.Common/tree/1.0.0
