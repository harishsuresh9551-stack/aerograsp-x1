using System;
using System.IO;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroConceptBuilder
{
    public static string Build(
        string path,
        string title,
        double[,] points,
        double depth,
        double r,
        double g,
        double b)
    {
        ISldWorks app = (ISldWorks)
            Marshal.GetActiveObject("SldWorks.Application");

        ModelDoc2 model = (ModelDoc2)app.NewPart();

        if (model == null)
            throw new Exception("Part template unavailable.");

        model.ClearSelection2(true);

        bool selected = model.Extension.SelectByID2(
            "Front Plane", "PLANE",
            0, 0, 0, false, 0, null, 0);

        if (!selected)
            throw new Exception("Front Plane unavailable.");

        SketchManager sk = model.SketchManager;
        sk.InsertSketch(true);

        int count = points.GetLength(0);

        for (int i = 0; i < count; i++)
        {
            int j = (i + 1) % count;

            sk.CreateLine(
                points[i,0], points[i,1], 0,
                points[j,0], points[j,1], 0);
        }

        sk.InsertSketch(true);

        Feature feat = model.FeatureManager.FeatureExtrusion2(
            true, false, false,
            0, 0, depth, depth,
            false, false, false, false,
            0, 0,
            false, false, false, false,
            true, true, true,
            0, 0, false);

        if (feat == null)
            throw new Exception("Geometry creation failed: " + title);

        feat.Name = title;

        model.MaterialPropertyValues = new double[] {
            r, g, b,
            0.35, 0.7, 0.6, 0.5, 0, 0
        };

        model.ClearSelection2(true);
        model.ShowNamedView2("*Isometric", 7);
        model.ViewZoomtofit2();
        model.GraphicsRedraw2();

        int errors = 0;
        int warnings = 0;

        bool saved = model.Extension.SaveAs(
            path, 0, 1, null,
            ref errors, ref warnings);

        if (!saved || !File.Exists(path))
            throw new Exception("Save failed: " + errors);

        return path;
    }

    public static string[] Generate(string folder, string stamp)
    {
        // Decorative exhibition components only.
        // Not functional aerial hardware.

        double[,] plaque = {
            {-0.07,-0.04},
            { 0.07,-0.04},
            { 0.08,-0.03},
            { 0.08, 0.03},
            { 0.07, 0.04},
            {-0.07, 0.04},
            {-0.08, 0.03},
            {-0.08,-0.03}
        };

        double[,] panel = {
            {-0.04,-0.02},
            { 0.04,-0.02},
            { 0.045,-0.015},
            { 0.045, 0.015},
            { 0.04, 0.02},
            {-0.04, 0.02},
            {-0.045, 0.015},
            {-0.045,-0.015}
        };

        double[,] cube = {
            {-0.015,-0.015},
            { 0.015,-0.015},
            { 0.015, 0.015},
            {-0.015, 0.015}
        };

        string a = Build(
            Path.Combine(folder,
                "Exhibition_Base_" + stamp + ".SLDPRT"),
            "Exhibition_Base",
            plaque, 0.01,
            0.12, 0.14, 0.17);

        string b = Build(
            Path.Combine(folder,
                "Status_Display_" + stamp + ".SLDPRT"),
            "Status_Display",
            panel, 0.005,
            0.025, 0.08, 0.14);

        string c = Build(
            Path.Combine(folder,
                "Virtual_Sample_" + stamp + ".SLDPRT"),
            "Virtual_Sample",
            cube, 0.03,
            0.95, 0.40, 0.05);

        return new string[] {a,b,c};
    }
}
