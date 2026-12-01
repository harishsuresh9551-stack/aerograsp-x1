using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroExhibitionMasterV2
{
    private ModelDoc2 doc;
    private ISldWorks app;

    private int featuresCreated = 0;

    private double[] graphite = {
        0.10, 0.12, 0.15,
        0.35, 0.70, 0.60, 0.50, 0, 0
    };

    private double[] silver = {
        0.65, 0.68, 0.72,
        0.35, 0.70, 0.70, 0.60, 0, 0
    };

    private double[] orange = {
        0.95, 0.36, 0.04,
        0.40, 0.70, 0.60, 0.50, 0, 0
    };

    private double[] darkBlue = {
        0.025, 0.075, 0.14,
        0.40, 0.60, 0.80, 0.70, 0, 0
    };

    private double[] cyan = {
        0.12, 0.65, 0.85,
        0.40, 0.70, 0.60, 0.50, 0, 0
    };

    // ======================================
    // API CONNECTION
    // ======================================

    public void Connect()
    {
        app = (ISldWorks)
            Marshal.GetActiveObject(
                "SldWorks.Application");

        if (app == null)
            throw new Exception(
                "SOLIDWORKS is unavailable.");

        Console.WriteLine(
            "SOLIDWORKS VERSION: " +
            app.RevisionNumber());

        Console.WriteLine("API CONNECTED");
    }

    // ======================================
    // DOCUMENT INITIALIZATION
    // ======================================

    private void NewModel()
    {
        doc = (ModelDoc2)app.NewPart();

        if (doc == null)
            throw new Exception(
                "Default Part template unavailable.");

        doc.ClearSelection2(true);

        Console.WriteLine(
            "NEW EXHIBITION DOCUMENT CREATED");
    }

    // ======================================
    // SKETCH ENGINE
    // ======================================

    private SketchManager BeginSketch()
    {
        doc.ClearSelection2(true);

        bool selected =
            doc.Extension.SelectByID2(
                "Front Plane",
                "PLANE",
                0, 0, 0,
                false,
                0,
                null,
                0);

        if (!selected)
            throw new Exception(
                "Front Plane unavailable.");

        SketchManager manager =
            doc.SketchManager;

        manager.InsertSketch(true);

        return manager;
    }

    private void Polygon(
        SketchManager manager,
        double[,] points)
    {
        int count = points.GetLength(0);

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;

            manager.CreateLine(
                points[i, 0],
                points[i, 1],
                0,
                points[next, 0],
                points[next, 1],
                0);
        }
    }

    // ======================================
    // EXTRUSION ENGINE
    // ======================================

    private Feature FinishFeature(
        SketchManager manager,
        string featureName,
        double depth,
        double[] color)
    {
        Feature sketch =
            (Feature)manager.ActiveSketch;

        if (sketch == null)
            throw new Exception(
                "Active sketch unavailable.");

        manager.InsertSketch(true);

        doc.ClearSelection2(true);

        if (!sketch.Select2(false, 0))
            throw new Exception(
                "Sketch selection failed.");

        Feature feature =
            doc.FeatureManager.FeatureExtrusion2(
                true,
                false,
                false,
                0,
                0,
                depth,
                depth,
                false,
                false,
                false,
                false,
                0,
                0,
                false,
                false,
                false,
                false,
                true,
                true,
                true,
                0,
                0,
                false);

        if (feature == null)
            throw new Exception(
                "Feature creation failed: " +
                featureName);

        feature.Name = featureName;

        ApplyColor(feature, color);

        featuresCreated++;

        Console.WriteLine(
            "CREATED: " + featureName);

        return feature;
    }

    // ======================================
    // APPEARANCE ENGINE
    // ======================================

    private void ApplyColor(
        Feature feature,
        double[] values)
    {
        try
        {
            object[] faces =
                feature.GetFaces() as object[];

            if (faces == null)
            {
                Console.WriteLine(
                    "WARNING: No appearance faces.");

                return;
            }

            foreach (object item in faces)
            {
                Face2 face = (Face2)item;

                face.MaterialPropertyValues =
                    values;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "APPEARANCE WARNING: " +
                ex.Message);
        }
    }

    // ======================================
    // DECORATIVE EXHIBITION BACKDROP
    // ======================================

    private void BuildBackdrop()
    {
        SketchManager sketch = BeginSketch();

        Polygon(sketch, new double[,] {
            {-0.12,-0.08},
            { 0.12,-0.08},
            { 0.13,-0.07},
            { 0.13, 0.07},
            { 0.12, 0.08},
            {-0.12, 0.08},
            {-0.13, 0.07},
            {-0.13,-0.07}
        });

        FinishFeature(
            sketch,
            "Exhibition_Backdrop",
            0.008,
            graphite);
    }

    // ======================================
    // ABSTRACT AEROGRASP VISUAL EMBLEM
    // Non-functional decorative geometry
    // ======================================

    private void BuildVisualEmblem()
    {
        SketchManager sketch = BeginSketch();

        Polygon(sketch, new double[,] {
            {-0.09, 0.035},
            {-0.055,0.035},
            {-0.025,0.060},
            { 0.025,0.060},
            { 0.055,0.035},
            { 0.09, 0.035},
            { 0.09, 0.015},
            { 0.04, 0.015},
            { 0.025,0.000},
            {-0.025,0.000},
            {-0.04, 0.015},
            {-0.09, 0.015}
        });

        FinishFeature(
            sketch,
            "AEROGRASP_Visual_Emblem",
            0.025,
            silver);
    }

    // ======================================
    // DECORATIVE MEDALLIONS
    // ======================================

    private void BuildMedallions()
    {
        SketchManager sketch = BeginSketch();

        sketch.CreateCircleByRadius(
            -0.095, -0.03, 0, 0.015);

        sketch.CreateCircleByRadius(
             0.095, -0.03, 0, 0.015);

        FinishFeature(
            sketch,
            "Metallic_Orange_Medallions",
            0.018,
            orange);
    }

    // ======================================
    // INTEGRATED DISPLAY MOCKUP
    // ======================================

    private void BuildDisplay()
    {
        SketchManager sketch = BeginSketch();

        Polygon(sketch, new double[,] {
            {-0.045,-0.040},
            { 0.045,-0.040},
            { 0.050,-0.035},
            { 0.050,-0.010},
            { 0.045,-0.005},
            {-0.045,-0.005},
            {-0.050,-0.010},
            {-0.050,-0.035}
        });

        FinishFeature(
            sketch,
            "Integrated_Display_Mockup",
            0.021,
            darkBlue);
    }

    // ======================================
    // DECORATIVE STATUS BARS
    // ======================================

    private void BuildStatusBars()
    {
        SketchManager sketch = BeginSketch();

        for (int i = 0; i < 3; i++)
        {
            double y = -0.014 - i * 0.008;

            sketch.CreateCenterRectangle(
                0.010,
                y,
                0,
                0.030,
                y + 0.002,
                0);
        }

        FinishFeature(
            sketch,
            "Illustrative_Status_Graphics",
            0.023,
            cyan);
    }

    // ======================================
    // PREMIUM BORDER ACCENTS
    // ======================================

    private void BuildAccents()
    {
        SketchManager sketch = BeginSketch();

        sketch.CreateCenterRectangle(
            0, -0.063, 0,
            0.095, -0.060, 0);

        sketch.CreateCenterRectangle(
            0, 0.069, 0,
            0.095, 0.072, 0);

        FinishFeature(
            sketch,
            "Exhibition_Accent_Strips",
            0.012,
            orange);
    }

    // ======================================
    // VALIDATE GENERATED GEOMETRY
    // ======================================

    private void Validate()
    {
        doc.ClearSelection2(true);

        doc.ForceRebuild3(false);

        PartDoc part = doc as PartDoc;

        if (part == null)
            throw new Exception(
                "Generated document is not a part.");

        object[] bodies =
            part.GetBodies2(0, true) as object[];

        if (bodies == null ||
            bodies.Length == 0)
        {
            throw new Exception(
                "No solid geometry found.");
        }

        Console.WriteLine(
            "SOLID BODY COUNT: " +
            bodies.Length);

        Console.WriteLine(
            "FEATURES CREATED: " +
            featuresCreated);
    }

    // ======================================
    // NATIVE FILE SAVING
    // ======================================

    private void SaveModel(string path)
    {
        doc.ClearSelection2(true);

        doc.ShowNamedView2(
            "*Isometric", 7);

        doc.ViewZoomtofit2();

        doc.GraphicsRedraw2();

        int errors = 0;
        int warnings = 0;

        bool saved =
            doc.Extension.SaveAs(
                path,
                0,
                1,
                null,
                ref errors,
                ref warnings);

        if (!saved ||
            errors != 0 ||
            !File.Exists(path) ||
            new FileInfo(path).Length == 0)
        {
            throw new Exception(
                "CAD save failed: " + errors);
        }

        Console.WriteLine(
            "MODEL SAVED: " + path);

        Console.WriteLine(
            "SAVE WARNINGS: " + warnings);
    }

    // ======================================
    // PRESENTATION IMAGE EXPORT
    // ======================================

    private bool ExportView(
        string name,
        string path)
    {
        try
        {
            doc.ClearSelection2(true);

            doc.ShowNamedView2(name, -1);

            doc.ViewZoomtofit2();

            doc.GraphicsRedraw2();

            bool saved =
                doc.SaveBMP(
                    path,
                    1600,
                    1000);

            if (!saved ||
                !File.Exists(path) ||
                new FileInfo(path).Length == 0)
            {
                Console.WriteLine(
                    "IMAGE EXPORT FAILED: " +
                    name);

                return false;
            }

            Console.WriteLine(
                "VIEW EXPORTED: " + name);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "EXPORT WARNING: " +
                ex.Message);

            return false;
        }
    }

    // ======================================
    // MAIN CAD BUILD PIPELINE
    // ======================================

    public string[] Build(
        string modelPath,
        string renderFolder,
        string stamp)
    {
        Connect();

        NewModel();

        BuildBackdrop();

        BuildVisualEmblem();

        BuildMedallions();

        BuildDisplay();

        BuildStatusBars();

        BuildAccents();

        Validate();

        SaveModel(modelPath);

        List<string> output =
            new List<string>();

        output.Add(modelPath);

        string[] views = {
            "*Isometric",
            "*Front",
            "*Right",
            "*Top",
            "*Back"
        };

        foreach (string view in views)
        {
            string path = Path.Combine(
                renderFolder,
                "AEROGRASP_" +
                view.Replace("*", "") +
                "_" + stamp + ".bmp");

            if (ExportView(view, path))
                output.Add(path);
        }

        doc.ShowNamedView2(
            "*Isometric", 7);

        doc.ViewZoomtofit2();

        doc.GraphicsRedraw2();

        return output.ToArray();
    }
}
