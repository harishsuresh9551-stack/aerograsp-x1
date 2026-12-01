using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroTabletopP10
{
    private ISldWorks app;

    private double[] graphite = {
        0.18, 0.20, 0.24,
        0.4, 0.7, 0.6, 0.5, 0, 0
    };

    private double[] orange = {
        0.95, 0.35, 0.05,
        0.4, 0.7, 0.6, 0.5, 0, 0
    };

    // Generic virtual geometry.
    // Independent of the aerial exterior concept.

    private void Connect()
    {
        app = (ISldWorks)
            Marshal.GetActiveObject(
                "SldWorks.Application");

        Console.WriteLine(
            "CONNECTED: " + app.RevisionNumber());
    }

    private void Save(
        ModelDoc2 doc,
        string path)
    {
        doc.ClearSelection2(true);

        int errors = 0;
        int warnings = 0;

        bool saved = doc.Extension.SaveAs(
            path, 0, 1, null,
            ref errors, ref warnings);

        if (!saved ||
            errors != 0 ||
            !File.Exists(path))
        {
            throw new Exception(
                "Save failed: " + errors);
        }

        Console.WriteLine(
            "SAVED: " + Path.GetFileName(path));
    }

    private ModelDoc2 CreateBlock(
        string path,
        string name,
        double width,
        double height,
        double depth,
        double[] color)
    {
        ModelDoc2 doc =
            (ModelDoc2)app.NewPart();

        if (doc == null)
            throw new Exception(
                "Part creation failed.");

        doc.ClearSelection2(true);

        bool selected =
            doc.Extension.SelectByID2(
                "Front Plane",
                "PLANE",
                0, 0, 0,
                false, 0, null, 0);

        if (!selected)
            throw new Exception(
                "Front plane unavailable.");

        SketchManager sm =
            doc.SketchManager;

        sm.InsertSketch(true);

        sm.CreateCenterRectangle(
            0, 0, 0,
            width / 2,
            height / 2,
            0);

        Feature sketch =
            (Feature)sm.ActiveSketch;

        sm.InsertSketch(true);

        doc.ClearSelection2(true);

        if (!sketch.Select2(false, 0))
            throw new Exception(
                "Sketch selection failed.");

        Feature feature =
            doc.FeatureManager.FeatureExtrusion2(
                true, false, false,
                0, 0,
                depth, depth,
                false, false,
                false, false,
                0, 0,
                false, false,
                false, false,
                true, true, true,
                0, 0, false);

        if (feature == null)
            throw new Exception(
                "Extrusion failed: " + name);

        feature.Name = name;

        object[] faces =
            feature.GetFaces() as object[];

        if (faces != null)
        {
            foreach (object item in faces)
            {
                Face2 face = (Face2)item;

                face.MaterialPropertyValues =
                    color;
            }
        }

        doc.ForceRebuild3(false);

        doc.ShowNamedView2(
            "*Isometric", 7);

        doc.ViewZoomtofit2();

        Save(doc, path);

        Console.WriteLine(
            "CREATED: " + name);

        return doc;
    }

    private void SetPosition(
        Component2 component,
        MathUtility math,
        double x,
        double y,
        double z)
    {
        double[] matrix = {
            1, 0, 0,
            0, 1, 0,
            0, 0, 1,
            x, y, z,
            1, 0, 0, 0
        };

        MathTransform transform =
            (MathTransform)
            math.CreateTransform(matrix);

        if (transform == null)
            throw new Exception(
                "Transform creation failed.");

        component.Transform2 = transform;

        double[] actual =
            component.Transform2.ArrayData
            as double[];

        if (actual == null ||
            Math.Abs(actual[9] - x) > 0.000001 ||
            Math.Abs(actual[10] - y) > 0.000001 ||
            Math.Abs(actual[11] - z) > 0.000001)
        {
            throw new Exception(
                "Position verification failed.");
        }
    }

    public void Build(string folder)
    {
        Connect();

        string basePath =
            Path.Combine(
                folder,
                "Exhibition_Base.SLDPRT");

        string cubePath =
            Path.Combine(
                folder,
                "Visual_Cube.SLDPRT");

        string assemblyPath =
            Path.Combine(
                folder,
                "Tabletop_Demo.SLDASM");

        // Create two harmless demonstration solids.

        CreateBlock(
            basePath,
            "Exhibition_Base",
            0.16,
            0.10,
            0.006,
            graphite);

        CreateBlock(
            cubePath,
            "Visual_Cube",
            0.020,
            0.020,
            0.020,
            orange);

        string template =
            app.GetDocumentTemplate(
                2, "", 0, 0, 0);

        if (String.IsNullOrEmpty(template) ||
            !File.Exists(template))
        {
            throw new Exception(
                "Assembly template missing.");
        }

        ModelDoc2 doc =
            (ModelDoc2)app.NewDocument(
                template, 0, 0, 0);

        AssemblyDoc assembly =
            doc as AssemblyDoc;

        if (assembly == null)
            throw new Exception(
                "Assembly creation failed.");

        Component2 baseComponent =
            assembly.AddComponent5(
                basePath,
                0, "", false, "",
                0, 0, 0);

        if (baseComponent == null)
            throw new Exception(
                "Base insertion failed.");

        doc.ClearSelection2(true);

        if (!baseComponent.IsFixed())
        {
            if (!baseComponent.Select4(
                false, null, false))
            {
                throw new Exception(
                    "Base selection failed.");
            }

            assembly.FixComponent();
        }

        if (!baseComponent.IsFixed())
            throw new Exception(
                "Base fixation failed.");

        doc.ClearSelection2(true);

        Component2 cube =
            assembly.AddComponent5(
                cubePath,
                0, "", false, "",
                0, 0, 0);

        if (cube == null)
            throw new Exception(
                "Cube insertion failed.");

        if (cube.IsFixed())
        {
            doc.ClearSelection2(true);

            if (!cube.Select4(
                false, null, false))
            {
                throw new Exception(
                    "Cube selection failed.");
            }

            assembly.UnfixComponent();
        }

        if (cube.IsFixed())
            throw new Exception(
                "Cube remains fixed.");

        MathUtility math =
            (MathUtility)app.GetMathUtility();

        if (math == null)
            throw new Exception(
                "Math utility unavailable.");

        doc.ClearSelection2(true);

        SetPosition(
            cube, math,
            -0.055, 0, 0.006);

        doc.ForceRebuild3(false);

        assembly.UpdateBox();

        doc.ShowNamedView2(
            "*Isometric", 7);

        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();

        Save(doc, assemblyPath);

        Console.WriteLine(
            "ASSEMBLY CREATED");

        // Prescribed virtual display movement only.
        // No flight, grasping, sensing or control logic.

        int frameCount = 40;
        int exported = 0;

        try
        {
            for (int i = 0;
                 i < frameCount;
                 i++)
            {
                double progress =
                    (double)i /
                    (frameCount - 1);

                double x =
                    -0.055 +
                    0.110 * progress;

                SetPosition(
                    cube,
                    math,
                    x,
                    0,
                    0.006);

                assembly.UpdateBox();

                doc.GraphicsRedraw2();

                Thread.Sleep(100);

                string framePath =
                    Path.Combine(
                        folder,
                        "frames",
                        "Frame_" +
                        i.ToString("D3") +
                        ".bmp");

                bool saved =
                    doc.SaveBMP(
                        framePath,
                        1280,
                        960);

                if (saved &&
                    File.Exists(framePath) &&
                    new FileInfo(framePath).Length > 0)
                {
                    exported++;
                }

                Console.WriteLine(
                    "FRAME " +
                    (i + 1) +
                    "/" + frameCount);
            }
        }
        finally
        {
            SetPosition(
                cube,
                math,
                -0.055, 0, 0.006);

            assembly.UpdateBox();

            doc.GraphicsRedraw2();

            Save(doc, assemblyPath);
        }

        Console.WriteLine(
            "VERIFIED POSITION SEQUENCE COMPLETE");

        Console.WriteLine(
            "FRAMES EXPORTED: " + exported);

        if (exported != frameCount)
        {
            throw new Exception(
                "Some presentation frames failed.");
        }

        Console.WriteLine(
            "TABLETOP DEMONSTRATION COMPLETE");
    }
}
