#if NET_4_6 || NET_STANDARD_2_0

using System.Linq;
using LibGit2Sharp;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.VC.Git
{
    /// <summary>
    /// Helper class with helper functions
    /// </summary>
    public static class GitUtils
    {
        /// <summary>
        /// Finds and retrieves Commit by parsing requested search string.
        /// </summary>
        /// <param name="repo">Repository where to search for a commit.</param>
        /// <param name="commitSearch">Commit search string.</param>
        /// <returns>Returns <see cref="Commit"/> instance.</returns>
        public static Commit GetCommit(IRepository repo, string commitSearch)
        {
            // if user is requesting current commit
            if (commitSearch.IsNullOrWhiteSpace() || commitSearch == "0" || commitSearch == "-0")
            {
                return repo.Head.Tip;
            }

            // if user is requesting relative commit
            if (commitSearch.StartsWith("-"))
            {
                if (!int.TryParse(commitSearch.Substring(1), out var num))
                    return null;

                return repo.Head.Commits.ElementAtOrDefault(num);
            }

            return repo.Lookup<Commit>(commitSearch);
        }

        /// <summary>
        /// Returns the sha of the latest commit at current branch for specified repository.
        /// </summary>
        /// <param name="repositoryPath">Path to a repository.</param>
        /// <returns>SHA of the commit.</returns>
        public static string GetLatestCommitHash(string repositoryPath)
        {
            if (!Repository.IsValid(repositoryPath))
                return string.Empty;

            using (var repo = new Repository(repositoryPath))
            {
                return repo.Head.Tip.Sha;
            }
        }

        /// <summary>
        /// Gets the name of a currently checked out branch for specified repository.
        /// </summary>
        /// <param name="repositoryPath">Path to a repository.</param>
        /// <returns>Name of the branch.</returns>
        public static string GetCurrentBranch(string repositoryPath)
        {
            if (!Repository.IsValid(repositoryPath))
                return string.Empty;

            using (var repo = new Repository(repositoryPath))
            {
                return repo.Head.FriendlyName;
            }
        }

        /// <summary>
        /// Checks whether there's a repository at given path.
        /// </summary>
        /// <param name="path">Path that will be checked.</param>
        /// <returns>Returns true if Git repository has been initialised at that path.</returns>
        public static bool IsGitRepo(string path)
        {
            return Repository.IsValid(path);
        }
    }
}

#endif