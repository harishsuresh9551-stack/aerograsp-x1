using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroPresentationP08
{
    public static int Run(
        string modelPath,
        string outputFolder)
    {
        ISldWorks app = (ISldWorks)
            Marshal.GetActiveObject(
                "SldWorks.Application");

        if (app == null)
            throw new Exception(
                "Open SOLIDWORKS first.");

        int errors = 0;
        int warnings = 0;

        ModelDoc2 doc = (ModelDoc2)
            app.OpenDoc6(
                modelPath,
                1,
                3,
                "",
                ref errors,
                ref warnings);

        if (doc == null)
            throw new Exception(
                "CAD open failed: " + errors);

        int activationError = 0;

        app.ActivateDoc3(
            doc.GetTitle(),
            false,
            0,
            ref activationError);

        if (activationError != 0)
            throw new Exception(
                "Document activation failed.");

        doc.ClearSelection2(true);

        doc.ShowNamedView2(
            "*Isometric",
            7);

        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();

        ModelView view =
            doc.ActiveView as ModelView;

        if (view == null)
            throw new Exception(
                "Active model view unavailable.");

        int exported = 0;
        int frames = 24;

        try
        {
            for (int i = 0; i < frames; i++)
            {
                doc.GraphicsRedraw2();

                Thread.Sleep(100);

                string path = Path.Combine(
                    outputFolder,
                    "Frame_" +
                    i.ToString("D3") +
                    ".bmp");

                bool saved =
                    doc.SaveBMP(
                        path,
                        1600,
                        1000);

                if (saved &&
                    File.Exists(path) &&
                    new FileInfo(path).Length > 0)
                {
                    exported++;

                    Console.WriteLine(
                        "EXPORTED FRAME: " +
                        (i + 1) +
                        "/" + frames);
                }
                else
                {
                    Console.WriteLine(
                        "FRAME EXPORT FAILED: " + i);
                }

                // Camera movement only.
                // No physical mechanism simulation.

                view.RotateAboutCenter(
                    0,
                    Math.PI * 2.0 / frames);
            }
        }
        finally
        {
            doc.ShowNamedView2(
                "*Isometric",
                7);

            doc.ViewZoomtofit2();
            doc.GraphicsRedraw2();
        }

        Console.WriteLine(
            "TOTAL FRAMES EXPORTED: " +
            exported);

        return exported;
    }
}
