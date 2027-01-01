# Contributing

This guide covers your machine: the tools, the build, the gallery, the tests, the updates of the icons and of the upstream code, and the release.
The [readme](README.md) says what the library is and how an application installs it.
[AGENTS.md](AGENTS.md) states the architecture and the conventions the code follows.

Run every command from the repository root.

## Getting started

1. Clone the repository:

   ```shell
   git clone https://github.com/lookup-foundation/desktop-ui-avalonia.git
   cd desktop-ui-avalonia
   ```

2. Create a branch from `main` for the issue.
3. Push the branch and open a draft pull request against `main`.

## Prerequisites

You can develop on Windows, Linux, and macOS.

- [.NET SDK](https://dotnet.microsoft.com/download) — the build and the tests. [global.json](global.json) selects the version.
- [JetBrains Rider](https://www.jetbrains.com/rider/) or [Visual Studio](https://visualstudio.microsoft.com/) — editing and debugging.
- [Native AOT prerequisites](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites) of your platform, optional — the [Native AOT check](#native-aot-check).
- [Avalonia Developer Tools](https://docs.avaloniaui.net/tools/developer-tools/installation), optional — the inspector of the gallery.

Restore the command-line tools that the build pipeline runs:

```shell
dotnet tool restore
```

## Repository layout

| Folder    | Contains                                                                           |
|-----------|------------------------------------------------------------------------------------|
| `source`  | The library, the theme, the opt-in packages, the playground, and the gallery.      |
| `tests`   | The tests, the benchmarks, and the Native AOT check application.                   |
| `build`   | The build pipeline.                                                                |
| `.github` | The workflows and the templates of the issues and the pull requests.               |
| `output`  | The packages and the applications that the build pipeline writes. Git ignores it.  |

## Building

1. Open `LookupFoundation.UI.Avalonia.slnx` in JetBrains Rider or Visual Studio.
2. Select the `Debug` configuration.
3. Build the solution with **Build | Build Solution**.

To build from the terminal:

```shell
dotnet build
```

The build treats a warning and a missing XML documentation comment as an error.

### Build pipeline

The [build pipeline](build/Program.cs) is the console project that the workflows run.
Each argument adds a stage:

| Argument      | Runs                                                                      |
|---------------|---------------------------------------------------------------------------|
| `compile`     | The compilation of the solution. A run without arguments runs this stage. |
| `test`        | The tests of the solution.                                                |
| `xaml-verify` | The check of the [XAML formatting](#xaml-formatting).                     |
| `xaml-format` | The [formatting](#xaml-formatting) of the XAML files.                     |
| `pack`        | The packages in `output/packages` and the gallery in `output/publish`.    |
| `aot`         | The [Native AOT check](#native-aot-check).                                |
| `icons`       | The update of the [Fluent System Icons](#fluent-system-icons-updates).    |
| `release`     | The push of the packages and the version tag of a [release](#releases).   |

For example, build the packages:

```shell
dotnet run --project build -c Release -- pack
```

Before you request a review, compile the solution, run the tests, and check the XAML formatting:

```shell
dotnet run --project build -c Release -- compile test xaml-verify
```

The [Compile solution](.github/workflows/Compile.yml) workflow runs these stages and the [Native AOT check](#native-aot-check) for each pull request.

## Gallery

The gallery shows every control of the library.
Run it to check your setup and to review a visual change:

1. Select the `LookupFoundation.UI.Avalonia.Gallery` run configuration in Rider.
2. Select **Run | Run 'LookupFoundation.UI.Avalonia.Gallery'**.

To run the gallery from the terminal:

```shell
dotnet run --project source/LookupFoundation.UI.Avalonia.Gallery
```

The gallery opens on the Home page.
In a Debug build, press F12 to open the Avalonia Developer Tools.

## Tests

In Rider, select **Tests | Run All Tests from Solution**.

To run the tests from the terminal:

```shell
dotnet test
```

To run the tests of one class, name the class in the filter:

```shell
dotnet test --project tests/LookupFoundation.UI.Avalonia.Tests --treenode-filter "/*/*/NavigationServiceTests/*"
```

The tests run without a display.

### Native AOT check

The check publishes a test application with Native AOT, starts it, and shows every control of the packages.
Run it after you add a control or a package reference:

```shell
dotnet run --project build -c Release -- pack aot
```

A trimming warning, an AOT warning, or a failed start fails the check.
The check opens a window and needs a desktop session.

## Benchmarks

To run every benchmark:

```shell
dotnet run --project tests/LookupFoundation.UI.Avalonia.Benchmarks -c Release
```

The comment above each benchmark class contains its last report.
After a run, replace the comment with the new report from `BenchmarkDotNet.Artifacts/results`.

## XAML formatting

[settings.xamlstyler](settings.xamlstyler) defines the formatting of the XAML files.
To format the files to the requirements of the repository:

```shell
dotnet run --project build -c Release -- xaml-format
```

Use this command in place of `dotnet xstyler`: the pipeline corrects the output of the tool.

## Fluent System Icons updates

1. Set `FluentSystemIcons:Version` in [build/appsettings.json](build/appsettings.json) to a release tag of [Fluent System Icons](https://github.com/microsoft/fluentui-system-icons/tags).
2. Generate the fonts and the `Symbol` enumeration:

   ```shell
   dotnet run --project build -c Release -- icons
   ```

3. Build the solution and run the tests.
   If the release renames or removes a symbol, the build fails where the code uses the symbol.

## Upstream code updates

An upstream branch stores the source of the Fluent 2 theme or of [ProCharts](https://github.com/wieslawsoltes/ProDataGrid) as its authors publish it.
[AGENTS.md](AGENTS.md#upstream-code) states how to mark a change of this source.

Update the theme together with the Avalonia packages.
Run the commands in a Bash shell:

1. Set the variables of the source that you update, with the tag of the release:

   | Variable     | Fluent 2 theme                               | ProCharts                                                 |
   |--------------|----------------------------------------------|-----------------------------------------------------------|
   | `NAME`       | `the Fluent 2 theme of Avalonia`             | `ProCharts`                                               |
   | `REPOSITORY` | `https://github.com/AvaloniaUI/Avalonia.git` | `https://github.com/wieslawsoltes/ProDataGrid.git`        |
   | `TAG`        | `12.2.2`                                     | `v12.2.0.1`                                               |
   | `FOLDERS`    | `src/Avalonia.Themes.Fluent2`                | `src/ProCharts src/ProCharts.Skia src/ProCharts.Avalonia` |
   | `DEPTH`      | `2`                                          | `1`                                                       |
   | `PROJECT`    | `source/LookupFoundation.UI.Avalonia.Theme`  | `source/LookupFoundation.UI.Avalonia.Charts`              |
   | `BRANCH`     | `upstream/fluent2`                           | `upstream/procharts`                                      |

   `DEPTH` is the number of parent folders that the import removes from each path.

2. Clone the release beside the repository:

   ```shell
   git clone --depth 1 --branch "$TAG" --no-checkout "$REPOSITORY" ../upstream-source
   ```

3. Replace the source on the upstream branch:

   ```shell
   git worktree add ../upstream-import "$BRANCH"
   cd ../upstream-import
   git rm -rq "$PROJECT"
   mkdir -p "$PROJECT"
   git -C ../upstream-source archive "$TAG" $FOLDERS | tar -x --strip-components="$DEPTH" -C "$PROJECT"
   find "$PROJECT" -name '*.csproj' -delete
   ```

4. If you update the theme, replace its namespace:

   ```shell
   grep -rl 'Avalonia.Themes.Fluent2' "$PROJECT" | xargs perl -pi -e 's/Avalonia\.Themes\.Fluent2/LookupFoundation.UI.Avalonia.Theme/g'
   ```

5. Commit the import, return to the repository, and remove the two folders:

   ```shell
   git add source && git commit -m "[Upstream] Import $NAME ${TAG#v}"
   git push
   cd -
   git worktree remove ../upstream-import
   rm -rf ../upstream-source
   ```

6. On your branch, record the import of Avalonia 12.2.2 as merged.
   Only the first update of the theme needs this step: the history of `main` starts without the import.

   ```shell
   git merge --strategy ours --allow-unrelated-histories 54b72612f372 -m "[Upstream] Record the import of the Fluent 2 theme of Avalonia 12.2.2"
   ```

7. If you update the theme, raise the Avalonia versions in [Directory.Packages.props](Directory.Packages.props).
8. Merge the upstream branch into your branch and resolve the conflicts in the lines with a `Lookup Foundation` comment.
9. Build the solution and run the tests.
10. Merge the pull request with a merge commit, never with a squash.

## Releases

GitVersion computes the version from the Git history and the tags:

| Commit                                    | Version                                                    |
|-------------------------------------------|------------------------------------------------------------|
| On `main`, with the tag `0.2.0`           | `0.2.0`                                                    |
| On `main`, with the tag `0.2.0-preview.1` | `0.2.0-preview.1`                                          |
| On `main`, without a tag                  | A preview of the next patch, for example `0.1.1-preview.4` |
| On `develop`                              | A beta of the next patch, for example `0.1.1-beta.3`       |

### Updating the changelog

Add a section with the version of the release to [CHANGELOG.md](CHANGELOG.md) and list the changes of the packages in it.

### Setting the version

Tag the commit on `main` and push the tag:

```shell
git tag 0.2.0 origin/main
git push origin 0.2.0
```

To publish a preview, add the label and its number to the tag: `0.2.0-preview.1`.
Without a tag, the workflow publishes a preview of the next patch.

### Publishing the release

1. Open **Actions** on the repository page.
2. Select the **Publish release** workflow.
3. Select **Run workflow** on `main`.

The workflow runs the tests and the Native AOT check, pushes the packages to the NuGet feed of the organization, and tags the commit with the version.

### Finishing a failed release

If the workflow fails before it pushes every package, select **Re-run failed jobs** on the page of the run.
The new attempt pushes only the missing packages.

If the feed has every package and the commit has no tag, tag the commit of the failed run with its version:

```shell
git tag <version> <commit>
git push origin <version>
```

## Troubleshooting

| Symptom                                                                       | Fix                                                                                     |
|-------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------|
| `The SDK 'Microsoft.NET.Sdk' specified could not be found`                    | Install the SDK version that [global.json](global.json) selects.                        |
| The build pipeline reports a version below the last tag.                      | Fetch the tags: `git fetch --tags`.                                                     |
| The version of the packages contains `no-branch`.                             | Check out a branch: GitVersion can't compute the version of a detached checkout.        |
| Rider marks symbols as unresolved after `pack`.                               | Run `dotnet restore` and reload the project in Rider: `pack` deletes the `obj` folders. |
| The Native AOT check fails with a missing linker or compiler.                 | Install the [Native AOT prerequisites](#prerequisites) of your platform.                |
| The Native AOT check fails at the start over SSH or in a container.           | Run the check in a desktop session.                                                     |
| F12 opens no inspector.                                                       | Install the [Avalonia Developer Tools](#prerequisites) and sign in at the first start.  |
| The release fails with `The version of every package is already in the feed`. | Follow [Finishing a failed release](#finishing-a-failed-release).                       |
