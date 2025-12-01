namespace Developer_Tools
{
	partial class Hub
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Hub));
			apps = new ListBox();
			versions = new ListBox();
			download = new Button();
			SuspendLayout();
			// 
			// apps
			// 
			apps.Enabled = false;
			apps.FormattingEnabled = true;
			apps.Location = new Point(12, 12);
			apps.Name = "apps";
			apps.Size = new Size(120, 394);
			apps.TabIndex = 0;
			apps.SelectedIndexChanged += apps_SelectedIndexChanged;
			// 
			// versions
			// 
			versions.Enabled = false;
			versions.FormattingEnabled = true;
			versions.Location = new Point(138, 12);
			versions.Name = "versions";
			versions.Size = new Size(120, 394);
			versions.TabIndex = 1;
			versions.SelectedIndexChanged += versions_SelectedIndexChanged;
			// 
			// download
			// 
			download.Enabled = false;
			download.Location = new Point(12, 412);
			download.Name = "download";
			download.Size = new Size(246, 26);
			download.TabIndex = 2;
			download.Text = "Download";
			download.UseVisualStyleBackColor = true;
			download.Click += download_Click;
			// 
			// Hub
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(270, 450);
			Controls.Add(download);
			Controls.Add(versions);
			Controls.Add(apps);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "Hub";
			Text = "Tool Hub";
			ResumeLayout(false);
		}

		#endregion

		private ListBox apps;
		private ListBox versions;
		private Button download;
	}
}