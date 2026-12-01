using System;
using System.IO;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;

public class AeroExhibitP05
{
    static void BeginSketch(ModelDoc2 doc)
    {
        doc.ClearSelection2(true);

        bool ok = doc.Extension.SelectByID2(
            "Front Plane", "PLANE",
            0,0,0,false,0,null,0);

        if (!ok)
            throw new Exception("Front Plane unavailable");

        doc.SketchManager.InsertSketch(true);
    }

    static void Polygon(ModelDoc2 doc, double[,] p)
    {
        for(int i=0; i<p.GetLength(0); i++)
        {
            int j=(i+1)%p.GetLength(0);

            doc.SketchManager.CreateLine(
                p[i,0],p[i,1],0,
                p[j,0],p[j,1],0);
        }
    }

    static Feature Extrude(
        ModelDoc2 doc, string name, double depth)
    {
        doc.SketchManager.InsertSketch(true);

        Feature f = doc.FeatureManager.FeatureExtrusion2(
            true,false,false,
            0,0,depth,depth,
            false,false,false,false,
            0,0,false,false,false,false,
            true,true,true,0,0,false);

        if(f == null)
            throw new Exception("Failed: " + name);

        f.Name = name;
        return f;
    }

    static void Color(
        Feature feature, double r,double g,double b)
    {
        object[] faces = feature.GetFaces() as object[];

        if(faces == null)
            throw new Exception("Appearance faces unavailable");

        foreach(object item in faces)
        {
            Face2 face = (Face2)item;

            face.MaterialPropertyValues = new double[]{
                r,g,b,0.35,0.7,0.6,0.5,0,0
            };
        }
    }

    public static string Build(string path)
    {
        ISldWorks app = (ISldWorks)
            Marshal.GetActiveObject("SldWorks.Application");

        ModelDoc2 doc = (ModelDoc2)app.NewPart();

        if(doc == null)
            throw new Exception("Part creation failed");

        // Decorative exhibition plaque

        BeginSketch(doc);

        Polygon(doc,new double[,]{
            {-0.09,-0.055},
            { 0.09,-0.055},
            { 0.10,-0.045},
            { 0.10, 0.045},
            { 0.09, 0.055},
            {-0.09, 0.055},
            {-0.10, 0.045},
            {-0.10,-0.045}
        });

        Feature basePlate =
            Extrude(doc,"Exhibition_Base",0.006);

        Color(basePlate,0.10,0.12,0.15);

        // Abstract, non-functional exterior relief

        BeginSketch(doc);

        Polygon(doc,new double[,]{
            {-0.075,0.015},
            {-0.040,0.015},
            {-0.025,0.040},
            { 0.025,0.040},
            { 0.040,0.015},
            { 0.075,0.015},
            { 0.075,-0.008},
            { 0.025,-0.008},
            { 0.015,-0.024},
            {-0.015,-0.024},
            {-0.025,-0.008},
            {-0.075,-0.008}
        });

        Feature relief =
            Extrude(doc,"Exterior_Visual_Relief",0.018);

        Color(relief,0.65,0.68,0.72);

        // Decorative status indicators

        BeginSketch(doc);

        doc.SketchManager.CreateCircleByRadius(
            -0.072,-0.032,0,0.008);

        doc.SketchManager.CreateCircleByRadius(
             0.072,-0.032,0,0.008);

        Feature indicators =
            Extrude(doc,"Orange_Indicators",0.012);

        Color(indicators,0.95,0.35,0.04);

        // Display mockup

        BeginSketch(doc);

        doc.SketchManager.CreateCenterRectangle(
            0,0.012,0,
            0.021,0.025,0);

        Feature screen =
            Extrude(doc,"Status_Screen_Mockup",0.021);

        Color(screen,0.02,0.07,0.12);

        doc.ClearSelection2(true);
        doc.ForceRebuild3(false);
        doc.ShowNamedView2("*Isometric",7);
        doc.ViewZoomtofit2();
        doc.GraphicsRedraw2();

        int errors=0;
        int warnings=0;

        bool saved=doc.Extension.SaveAs(
            path,0,1,null,ref errors,ref warnings);

        if(!saved || !File.Exists(path))
            throw new Exception("Save failed: "+errors);

        return path;
    }
}
