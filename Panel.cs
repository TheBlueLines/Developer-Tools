using System.Diagnostics;
using IWshRuntimeLibrary;

namespace Developer_Tools
{
	public partial class Home : Form
	{
		private List<string> paths = new();
		private List<Process> processes = new();
		private Button[] buttons;
		public Home()
		{
			InitializeComponent();
			buttons = Controls.OfType<Button>().ToArray();
			Array.Reverse(buttons);
			Respring();
		}
		private void Home_FormClosing(object sender, FormClosingEventArgs e)
		{
			List<Task> tasks = new();
			foreach (Process process in processes)
			{
				Task task = new(() => process.CloseMainWindow());
				task.Start();
				tasks.Add(task);
			}
			Task.WhenAll(tasks);
		}
		private void StartProcess(string path)
		{
			Process process = new()
			{
				StartInfo = new()
				{
					FileName = path,
					WorkingDirectory = Path.GetDirectoryName(path),
					UseShellExecute = true
				}
			};
			processes.Add(process);
			process.Start();
		}
		private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Developer Tools v0.1\nCreated by TheBlueLines", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		private void appHubToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Hub hub = new();
			hub.ShowDialog();
			if (hub.needRefresh)
			{
				Respring();
			}
		}
		private void Wipe()
		{
			paths.Clear();
			foreach (Button button in buttons)
			{
				button.Text = string.Empty;
				button.Enabled = false;
				button.Click -= button_Click;
			}
		}
		private void Respring()
		{
			Wipe();
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Developer Tools");
			if (Directory.Exists(path))
			{
				string[] directories = Directory.GetDirectories(path);
				int counter = 0;
				foreach (string directory in directories)
				{
					paths.Add(directory);
					buttons[counter].Text = Path.GetFileName(directory);
					buttons[counter].Enabled = true;
					buttons[counter].Click += button_Click;
					counter += 1;
				}
				foreach (string link in Directory.GetFiles(path, "*.lnk"))
				{
					Type? type = Type.GetTypeFromProgID("WScript.Shell");
					if (type != null)
					{
						object? obj = Activator.CreateInstance(type);
						if (obj != null)
						{
							IWshShell wsh = (IWshShell)obj;
							IWshShortcut sc = (IWshShortcut)wsh.CreateShortcut(link);
							paths.Add(sc.TargetPath);
							buttons[counter].Text = Path.GetFileNameWithoutExtension(link);
							buttons[counter].Enabled = true;
							buttons[counter].Click += button_Click;
							counter += 1;
						}
					}
				}
			}
		}
		private void button_Click(object? sender, EventArgs e)
		{
			if (sender != null)
			{
				Button button = (Button)sender;
				string directory = paths[button.TabIndex - 9];
				string? exePath = Directory.GetFiles(directory, "*.exe").FirstOrDefault();
				if (exePath != null)
				{
					StartProcess(exePath);
				}
				else
				{
					MessageBox.Show("Executable not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				return;
			}
			throw new Exception("Button is null.");
		}
	}
}