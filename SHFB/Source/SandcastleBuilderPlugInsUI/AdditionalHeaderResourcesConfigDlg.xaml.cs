//===============================================================================================================
// System  : Sandcastle Help File Builder Plug-Ins
// File    : AdditionalHeaderResourcesConfigDlg.cs
// Author  : Eric Woodruff  (Eric@EWoodruff.us)
// Updated : 12/30/2026
// Note    : Copyright 2026, Eric Woodruff, All rights reserved
//
// This file contains a form that is used to configure the settings for the Additional Header Resources plug-in
//
// This code is published under the Microsoft Public License (Ms-PL).  A copy of the license should be
// distributed with the code and can be found at the project website: https://GitHub.com/EWSoftware/SHFB.  This
// notice, the author's name, and all copyright notices must remain intact in all applications, documentation,
// and source files.
//
//    Date     Who  Comments
// ==============================================================================================================
// 12/29/2026  EFW  Created the code
//===============================================================================================================

using System;
using System.Windows;
using System.Xml.Linq;

using Sandcastle.Core;
using Sandcastle.Core.PlugIn;
using Sandcastle.Core.Project;

using Sandcastle.Platform.Windows;

namespace SandcastleBuilder.PlugIns.UI;

/// <summary>
/// This form is used to configure the settings for the Additional Header Resources plug-in
/// </summary>
public partial class AdditionalHeaderResourcesConfigDlg : Window
{
    #region Plug-in configuration editor factory for MEF
    //=====================================================================

    /// <summary>
    /// This allows editing of the plug-in configuration
    /// </summary>
    [PlugInConfigurationEditorExport("Additional Header Resources")]
    public sealed class Factory : IPlugInConfigurationEditor
    {
        /// <inheritdoc />
        public bool EditConfiguration(ISandcastleProject project, XElement configuration)
        {
            var dlg = new AdditionalHeaderResourcesConfigDlg(configuration);

            return dlg.ShowModalDialog() ?? false;
        }
    }
    #endregion

    #region Private data members
    //=====================================================================

    private readonly XElement configuration;

    #endregion

    #region Constructor
    //=====================================================================

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="configuration">The current configuration element</param>
    public AdditionalHeaderResourcesConfigDlg(XElement configuration)
    {
        InitializeComponent();

        this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

        // Load the current settings or assign some default examples
        if(configuration.FirstNode != null)
            txtElements.Text = String.Join(Environment.NewLine, configuration.Nodes());
        else
        {
            txtElements.Text = @"<meta name=""ItemName"" content=""Item value"" />
<stylesheet name=""{@StylesheetPath}added-stylesheet.css"" />
<script name=""{@ScriptPath}added-script.js"" />";
        }
    }
    #endregion

    #region Event handlers
    //=====================================================================

    /// <summary>
    /// View help for this plug-in
    /// </summary>
    /// <param name="sender">The sender of the event</param>
    /// <param name="e">The event arguments</param>
    private void btnHelp_Click(object sender, RoutedEventArgs e)
    {
        UiUtility.ShowHelpTopic("AddHeaderResPlugIn");
    }

    /// <summary>
    /// Go to the project site
    /// </summary>
    /// <param name="sender">The sender of the event</param>
    /// <param name="e">The event arguments</param>
    private void lnkProjectSite_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(e.Uri.ToString());
        }
        catch(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            MessageBox.Show("Unable to launch link target.  Reason: " + ex.Message, Constants.AppName,
                MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }
    }

    /// <summary>
    /// Validate the configuration and save it
    /// </summary>
    /// <param name="sender">The sender of the event</param>
    /// <param name="e">The event arguments</param>
    private void btnOK_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var elements = XElement.Parse("<elements>" + txtElements.Text + "</elements>");

            configuration.ReplaceNodes(elements.Nodes());

            this.DialogResult = true;
            this.Close();
        }
        catch(System.Xml.XmlException ex)
        {
            txtElements.SetValidationState(false, "The content does not appear to be valid XML: " + ex.Message);
        }
    }
    #endregion
}
