using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Managers;
#if NET_4_6 || NET_STANDARD_2_0
using HardCodeLab.RockTomate.Core.VC.Git;
#endif

namespace HardCodeLab.RockTomate.Core.Definitions
{
    /// <summary>
    /// Used to define built in variables for Job Context to use.
    /// </summary>
    public static class RootVariableDefinitions
    {
        private const bool UseFormula = false;
        private const bool RootVariablesReadOnly = true;

        private static Dictionary<string, BaseField> _rootVariables;

        /// <summary>
        /// Returns all root variables
        /// </summary>
        public static Dictionary<string, BaseField> RootVariables
        {
            get
            {
                if (_rootVariables == null)
                {
                    _rootVariables = RootVarList.ToDictionary(x => x.Name, x =>
                    {
                        // we set all variables to not use formula and read-only
                        x.UseFormula = UseFormula;
                        x.IsReadOnly = RootVariablesReadOnly;
                        return x;
                    });
                }

                return _rootVariables;
            }
        }

        private static readonly List<BaseField> RootVarList = new List<BaseField>
        {
            Field<char>.Create("DirSeparatorChar", Path.DirectorySeparatorChar),
            Field<char>.Create("AltDirSeparatorChar", Path.AltDirectorySeparatorChar),
            Field<char>.Create("PathSeparatorChar", Path.PathSeparator),
            Field<char>.Create("VolumeSeparatorChar", Path.VolumeSeparatorChar),
            Field<string>.Create("NewLine", Environment.NewLine),
            Field<string>.Create("AssetsDir", Application.dataPath),
            Field<string>.Create("ProjectDir", PathHelpers.GetDirectoryName(Application.dataPath)),
            Field<string>.Create("LibraryDir", PathHelpers.Combine(PathHelpers.GetDirectoryName(Application.dataPath), "Library")),
            Field<string>.Create("StreamingAssetsDir", Application.streamingAssetsPath),
            Field<string>.Create("TempCacheDir", Application.temporaryCachePath),
            Field<string>.Create("ProductName", Application.productName),
#if UNITY_5_6_OR_NEWER
            Field<string>.Create("BuildGUID", Application.buildGUID),
#endif
            Field<string>.Create("CloudProjectID", Application.cloudProjectId),
            Field<string>.Create("CompanyName", Application.companyName),
            Field<string>.Create("InstallerName", Application.installerName),
            Field<ApplicationInstallMode>.Create("InstallMode", Application.installMode),
            Field<bool>.Create("HasProLicense", Application.HasProLicense()),
            Field<SystemLanguage>.Create("SystemLanguage", Application.systemLanguage),
            Field<string>.Create("AbsoluteURL", Application.absoluteURL),
            Field<string>.Create("PersistentDataDir", Application.persistentDataPath),
            Field<string>.Create("UnityVersion", Application.unityVersion),
            Field<string>.Create("UnityDir", Path.GetDirectoryName(EditorApplication.applicationPath)),
            Field<string[]>.Create("CommandLineArgs", Environment.CommandLine.Split(' ')),
            Field<bool>.Create("IsEditor", () => Application.isEditor),
            Field<bool>.Create("IsBatchMode", RockTomateDefinitions.General.IsBatchMode),
            Field<bool>.Create("IsTempProject", EditorApplication.isTemporaryProject),
            Field<BuildTarget[]>.Create("TargetPlatforms", BuildTargetHelpers.GetSupportedBuildTargets().ToArray()),
            Field<string>.Create("DesktopDir", PathHelpers.FixSlashes(Environment.GetFolderPath(Environment.SpecialFolder.Desktop))),
            Field<string>.Create("AppDataDir", PathHelpers.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))),
            Field<string>.Create("LocalAppDataDir", PathHelpers.FixSlashes(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))),
            Field<string[]>.Create("CompileSymbols", PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget)).Split(';')),
            Field<ScriptingRuntimeVersion>.Create("ScriptingRuntimeVersion", PlayerSettings.scriptingRuntimeVersion),
            DynamicField<string>.Create("WorkDir", () => PathHelpers.FixSlashes(Environment.CurrentDirectory)),
            DynamicField<string>.Create("RunningJobName", () => JobSessionController.RunningJobName),
            DynamicField<string>.Create("RunningJobId", () => JobSessionController.RunningJobId.ToString()),
            DynamicField<string>.Create("RunningJobPath", () => JobSessionController.RunningJobPath),
            DynamicField<DateTime>.Create("CurrentTime", () => DateTime.Now),
            DynamicField<bool>.Create("IsPlaying", () => EditorApplication.isPlaying),
            DynamicField<string>.Create("AppVersion", () => Application.version),
            DynamicField<bool>.Create("IsPaused", () => EditorApplication.isPaused),
            DynamicField<bool>.Create("IsConsole", () => Application.isConsolePlatform),
            DynamicField<bool>.Create("IsMobile", () => Application.isMobilePlatform),
            DynamicField<bool>.Create("IsOnline", () => Application.internetReachability != NetworkReachability.NotReachable),
            DynamicField<bool>.Create("IsBuilding", () => BuildPipeline.isBuildingPlayer),
            DynamicField<bool>.Create("IsCompiling", () => EditorApplication.isCompiling),
            DynamicField<double>.Create("TimeSinceStartup", () => EditorApplication.timeSinceStartup),
            DynamicField<BuildTarget>.Create("CurrentBuildTarget", () => EditorUserBuildSettings.activeBuildTarget),
#if NET_4_6 || NET_STANDARD_2_0
            DynamicField<string>.Create("GitCurrentBranch", () => GitUtils.GetCurrentBranch(PathHelpers.GetDirectoryName(Application.dataPath))),
            DynamicField<string>.Create("GitLastCommitHash", () => GitUtils.GetLatestCommitHash(PathHelpers.GetDirectoryName(Application.dataPath))),
            DynamicField<bool>.Create("IsGitRepo", () => GitUtils.IsGitRepo(PathHelpers.GetDirectoryName(Application.dataPath))),
#endif
        }
        .OrderBy(x => x.Name)
        .ToList();
    }
}