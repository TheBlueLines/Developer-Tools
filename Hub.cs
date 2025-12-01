using System.IO.Compression;
using TTMC.GitHub;

namespace Developer_Tools
{
	public partial class Hub : Form
	{
		public bool needRefresh = false;
		private List<GitHub> applications = new();
		public Hub()
		{
			LoadDefaultApplicaitons();
			InitializeComponent();
			RenderApps();
		}
		private void download_Click(object sender, EventArgs e)
		{
			GitHub selectedApp = applications[apps.SelectedIndex];
			Release selectedRelease = selectedApp.Releases()[versions.SelectedIndex];
			if (selectedRelease.assets != null)
			{
				foreach (Asset asset in selectedRelease.assets.Where(x => !string.IsNullOrEmpty(x.name) && x.name.EndsWith(".zip")))
				{
					Stream stream = asset.Download();
					ZipArchive archive = new(stream);
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Developer Tools", selectedApp.repo);
					archive.ExtractToDirectory(path, true);
					stream.Close();
					archive.Dispose();
				}
				needRefresh = true;
				Close();
				return;
			}
			throw new Exception("No downloadable assets found.");
		}
		private void LoadDefaultApplicaitons()
		{
			List<string> names = new() { "Clark", "Server-Manager", "Realmlist-Selector", "Notepad-Extra", "Quasar", "Cosy", "Bird-Index", "Atlantic-Editor", "Lithium-Launcher", "InnerEditor", "Enhancer", "Wimmer", "TCG-Creator", "Dalaran" };
			names.Sort();
			foreach (string name in names)
			{
				applications.Add(new GitHub("TheBlueLines", name));
			}
		}
		private void RenderApps()
		{
			apps.Items.Clear();
			foreach (GitHub github in applications)
			{
				apps.Items.Add(github.repo);
			}
			apps.Enabled = true;
		}
		private void RenderVersions(GitHub gitHub)
		{
			versions.Items.Clear();
			foreach (Release release in gitHub.Releases())
			{
				versions.Items.Add(release.name ?? "Unknown");
			}
			versions.Enabled = true;
		}
		private void apps_SelectedIndexChanged(object sender, EventArgs e)
		{
			download.Enabled = false;
			GitHub selectedApp = applications[apps.SelectedIndex];
			RenderVersions(selectedApp);
		}
		private void versions_SelectedIndexChanged(object sender, EventArgs e)
		{
			download.Enabled = true;
		}
	}
}