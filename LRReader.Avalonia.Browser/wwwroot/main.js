import { dotnet } from './_framework/dotnet.js'

const is_browser = typeof window != "undefined";
if (!is_browser) throw new Error(`Expected to be running in a browser`);

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .withEnvironmentVariable('XDG_DATA_HOME', '/data/local')
    .withEnvironmentVariable('XDG_CONFIG_HOME', '/data/roaming')
    .create();

const FS = dotnetRuntime.Module.FS;
FS.mkdir('/data');
FS.mount(FS.filesystems.IDBFS, { autoPersist: true }, '/data');

// Sync existing IndexedDB files first
await new Promise((resolve, reject) => {
    FS.syncfs(true, (err) => (err ? reject(err) : resolve()));
});

// Ensure subdirectories exist so GetFolderPath() doesn't return empty string
FS.mkdirTree('/data/local');
FS.mkdirTree('/data/roaming');

const config = dotnetRuntime.getConfig();

await dotnetRuntime.runMain(config.mainAssemblyName, [globalThis.location.href]);
