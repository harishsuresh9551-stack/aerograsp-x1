using System;
using System.IO;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroExteriorP09
{
    private ModelDoc2 doc;

    // Arbitrary visual sculpture scale.

    private const double S = 0.1;

    private double[] graphite = {
        0.16, 0.18, 0.21,
        0.4, 0.7, 0.6, 0.5, 0, 0
    };

    private double[] silver = {
        0.65, 0.68, 0.72,
        0.4, 0.7, 0.7, 0.6, 0, 0
    };

    private double[] orange = {
        0.95, 0.35, 0.04,
        0.4, 0.7, 0.6, 0.5, 0, 0
    };

    private double[] blue = {
        0.02, 0.18, 0.30,
        0.4, 0.7, 0.8, 0.7, 0, 0
    };

    private double[] cyan = {
        0.10, 0.70, 0.95,
        0.4, 0.7, 0.6, 0.5, 0, 0
    };

    private SketchManager BeginSketch()
    {
        doc.ClearSelection2(true);

        bool selected =
            doc.Extension.SelectByID2(
                "Front Plane",
                "PLANE",
                0, 0, 0,
                false, 0, null, 0);

        if (!selected)
            throw new Exception(
                "Front plane not found.");

        SketchManager sm = doc.SketchManager;

        sm.InsertSketch(true);

        return sm;
    }

    private void Polygon(
        SketchManager sm,
        double[,] points)
    {
        int n = points.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            int next = (i + 1) % n;

            sm.CreateLine(
                points[i,0] * S,
                points[i,1] * S,
                0,
                points[next,0] * S,
                points[next,1] * S,
                0);
        }
    }

    private void Color(
        Feature feature,
        double[] values)
    {
        object[] faces =
            feature.GetFaces() as object[];

        if (faces == null)
            return;

        foreach (object item in faces)
        {
            Face2 face = (Face2)item;
            face.MaterialPropertyValues = values;
        }
    }

    private Feature Extrude(
        SketchManager sm,
        string name,
        double depth,
        double[] appearance)
    {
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
                depth * S,
                depth * S,
                false, false,
                false, false,
                0, 0,
                false, false,
                false, false,
                true, true, true,
                0, 0, false);

        if (feature == null)
            throw new Exception(
                "Creation failed: " + name);

        feature.Name = name;

        Color(feature, appearance);

        Console.WriteLine("CREATED: " + name);

        return feature;
    }

    // Continuous decorative exterior sculpture.
    // No mechanical interfaces or flying hardware.

    private void Exterior()
    {
        SketchManager sm = BeginSketch();

        Polygon(sm, new double[,] {
            { 0.00, 0.52 },
            { 0.28, 0.36 },
            { 0.56, 0.54 },
            { 0.78, 0.53 },
            { 0.83, 0.30 },
            { 0.43, 0.10 },
            { 0.43,-0.10 },
            { 0.83,-0.30 },
            { 0.78,-0.53 },
            { 0.56,-0.54 },
            { 0.28,-0.36 },
            { 0.00,-0.52 },
            {-0.28,-0.36 },
            {-0.56,-0.54 },
            {-0.78,-0.53 },
            {-0.83,-0.30 },
            {-0.43,-0.10 },
            {-0.43, 0.10 },
            {-0.83, 0.30 },
            {-0.78, 0.53 },
            {-0.56, 0.54 },
            {-0.28, 0.36 }
        });

        Extrude(
            sm,
            "Continuous_Visual_Sculpture",
            0.16,
            graphite);
    }

    // Solid decorative pods, not motor housings.

    private void DecorativePods()
    {
        SketchManager sm = BeginSketch();

        double[,] centers = {
            {-0.69, 0.42},
            { 0.69, 0.42},
            {-0.69,-0.42},
            { 0.69,-0.42}
        };

        for (int i = 0; i < 4; i++)
        {
            sm.CreateCircleByRadius(
                centers[i,0] * S,
                centers[i,1] * S,
                0,
                0.19 * S);
        }

        Extrude(
            sm,
            "Solid_Decorative_Pods",
            0.24,
            orange);
    }

    private void PodDecoration()
    {
        SketchManager sm = BeginSketch();

        double[,] centers = {
            {-0.69, 0.42},
            { 0.69, 0.42},
            {-0.69,-0.42},
            { 0.69,-0.42}
        };

        for (int i = 0; i < 4; i++)
        {
            sm.CreateCircleByRadius(
                centers[i,0] * S,
                centers[i,1] * S,
                0,
                0.13 * S);
        }

        Extrude(
            sm,
            "Sealed_Visual_Caps",
            0.27,
            graphite);
    }

    private void CentralSculpture()
    {
        SketchManager sm = BeginSketch();

        Polygon(sm, new double[,] {
            { 0.00, 0.43 },
            { 0.24, 0.22 },
            { 0.29, 0.04 },
            { 0.22,-0.26 },
            { 0.00,-0.40 },
            {-0.22,-0.26 },
            {-0.29, 0.04 },
            {-0.24, 0.22 }
        });

        Extrude(
            sm,
            "Futuristic_Central_Exterior",
            0.36,
            silver);
    }

    private void Display()
    {
        SketchManager sm = BeginSketch();

        Polygon(sm, new double[,] {
            {-0.16, 0.12},
            { 0.16, 0.12},
            { 0.19, 0.08},
            { 0.19,-0.10},
            { 0.15,-0.14},
            {-0.15,-0.14},
            {-0.19,-0.10},
            {-0.19, 0.08}
        });

        Extrude(
            sm,
            "Integrated_Display_Mockup",
            0.39,
            blue);
    }

    private void DisplayGraphics()
    {
        SketchManager sm = BeginSketch();

        for (int i = 0; i < 3; i++)
        {
            double y = 0.065 - i * 0.055;

            sm.CreateCenterRectangle(
                0,
                y * S,
                0,
                0.115 * S,
                (y + 0.009) * S,
                0);
        }

        Extrude(
            sm,
            "Decorative_Display_Graphics",
            0.395,
            cyan);
    }

    private void NoseAccent()
    {
        SketchManager sm = BeginSketch();

        Polygon(sm, new double[,] {
            { 0.00,0.36 },
            { 0.09,0.27 },
            { 0.00,0.22 },
            {-0.09,0.27 }
        });

        Extrude(
            sm,
            "Orange_Identity_Accent",
            0.37,
            orange);
    }

    public void Build(
        string output,
        string preview)
    {
        ISldWorks app = (ISldWorks)
            Marshal.GetActiveObject(
                "SldWorks.Application");

        Console.WriteLine(
            "CONNECTED: " + app.RevisionNumber());

        doc = (ModelDoc2)app.NewPart();

        if (doc == null)
            throw new Exception(
                "New document creation failed.");

        Exterior();
        DecorativePods();
        PodDecoration();
        CentralSculpture();
        Display();
        DisplayGraphics();
        NoseAccent();

        doc.ClearSelection2(true);

        doc.ForceRebuild3(false);

        PartDoc part = doc as PartDoc;

        object[] bodies =
            part.GetBodies2(0, true) as object[];

        if (bodies == null || bodies.Length != 1)
            throw new Exception(
                "Expected one continuous visual solid.");

        doc.ShowNamedView2("*Isometric", 7);

        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();

        int errors = 0;
        int warnings = 0;

        bool saved = doc.Extension.SaveAs(
            output, 0, 1, null,
            ref errors, ref warnings);

        if (!saved || errors != 0 ||
            !File.Exists(output))
        {
            throw new Exception(
                "Save failed: " + errors);
        }

        Console.WriteLine("CAD MODEL SAVED");
        Console.WriteLine(output);

        bool imageSaved =
            doc.SaveBMP(preview, 1600, 1200);

        if (imageSaved && File.Exists(preview))
            Console.WriteLine("PREVIEW SAVED");
        else
            Console.WriteLine("PREVIEW EXPORT WARNING");

        Console.WriteLine(
            "EXTERIOR CONCEPT BUILD COMPLETE");
    }
}
