using System;
using System.IO;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroAssemblyBuilderV1
{
    public static void Build(
        string[] parts,
        string output,
        string iso,
        string front)
    {
        ISldWorks app = (ISldWorks)
            Marshal.GetActiveObject(
                "SldWorks.Application");

        Console.WriteLine(
            "SOLIDWORKS: " + app.RevisionNumber());

        // Load existing original visual components.

        foreach (string path in parts)
        {
            if (!File.Exists(path))
                throw new Exception(
                    "Missing part: " + path);

            int errors = 0;
            int warnings = 0;

            ModelDoc2 part = (ModelDoc2)
                app.OpenDoc6(
                    path, 1, 1, "",
                    ref errors, ref warnings);

            if (part == null)
                throw new Exception(
                    "Unable to open: " + path);

            Console.WriteLine(
                "LOADED: " + Path.GetFileName(path));
        }

        // Create one native assembly.

        string template = app.GetDocumentTemplate(
            2, "", 0, 0, 0);

        if (String.IsNullOrEmpty(template) ||
            !File.Exists(template))
            throw new Exception(
                "Default assembly template missing.");

        ModelDoc2 doc = (ModelDoc2)
            app.NewDocument(template, 0, 0, 0);

        if (doc == null)
            throw new Exception(
                "Assembly creation failed.");

        AssemblyDoc assembly = doc as AssemblyDoc;

        if (assembly == null)
            throw new Exception(
                "Invalid assembly document.");

        // Static exhibition layout.
        // These positions arrange visual sample parts.
        // They are not functional drone dimensions.

        for (int i = 0; i < parts.Length; i++)
        {
            double x = i * 0.30;
            double y = 0;
            double z = 0;

            Component2 component =
                assembly.AddComponent5(
                    parts[i],
                    0,
                    "",
                    false,
                    "",
                    x, y, z);

            if (component == null)
                throw new Exception(
                    "Component insertion failed: " +
                    parts[i]);

            doc.ClearSelection2(true);

            if (!component.IsFixed())
            {
                bool selected =
                    component.Select4(
                        false, null, false);

                if (!selected)
                    throw new Exception(
                        "Component selection failed.");

                assembly.FixComponent();

                if (!component.IsFixed())
                    throw new Exception(
                        "Component fixing failed.");
            }

            Console.WriteLine(
                "ASSEMBLED: " + component.Name2);
        }

        doc.ClearSelection2(true);
        doc.ForceRebuild3(false);

        int count = assembly.GetComponentCount(true);

        if (count != parts.Length)
            throw new Exception(
                "Unexpected component count: " + count);

        doc.ShowNamedView2("*Isometric", 7);
        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();

        // Save native assembly.

        int saveErrors = 0;
        int saveWarnings = 0;

        bool saved = doc.Extension.SaveAs(
            output, 0, 1, null,
            ref saveErrors, ref saveWarnings);

        if (!saved ||
            saveErrors != 0 ||
            !File.Exists(output))
        {
            throw new Exception(
                "Assembly save failed: " + saveErrors);
        }

        Console.WriteLine(
            "ASSEMBLY SAVED: " + output);

        Console.WriteLine(
            "COMPONENT COUNT: " + count);

        // Export presentation images.

        ExportView(doc, "*Isometric", 7, iso);
        ExportView(doc, "*Front", 1, front);

        // Restore final 3D view.

        doc.ClearSelection2(true);
        doc.ShowNamedView2("*Isometric", 7);
        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();
    }

    static void ExportView(
        ModelDoc2 doc,
        string view,
        int viewId,
        string path)
    {
        try
        {
            doc.ShowNamedView2(view, viewId);
            doc.ViewZoomtofit2();
            doc.GraphicsRedraw2();

            int errors = 0;
            int warnings = 0;

            bool saved = doc.Extension.SaveAs(
                path, 0, 1, null,
                ref errors, ref warnings);

            if (!saved || errors != 0 ||
                !File.Exists(path))
            {
                Console.WriteLine(
                    "IMAGE EXPORT WARNING: " + errors);
                return;
            }

            Console.WriteLine(
                "IMAGE EXPORTED: " + path);
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "IMAGE EXPORT WARNING: " + ex.Message);
        }
    }
}
