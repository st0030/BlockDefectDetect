using System;
using System.Collections.Generic;
using System.Windows.Forms;
 using Cognex.VisionPro;

namespace xbDefectDect
{
  static class Program
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      FrmMainUI FMUI = new FrmMainUI();
            
            Application.Run(FMUI);
         //   Application.Run(new Frm_Welcome());
            /* Application.Run(new FrmManager());*/
            //   Application.Run(new FrmFileManager());
            /*  CogFrameGrabbers frameGrabbers = new CogFrameGrabbers();
               for (int i = 0; i < frameGrabbers.Count; i++)
               {
                 frameGrabbers[i].Disconnect(false);
               }*/
        }
  }
}