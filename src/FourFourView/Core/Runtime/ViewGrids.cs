using System;
using System.Collections.Generic;
using Rhino;
using Rhino.Display;

namespace FourFourView.Core.Runtime
{
  /// <summary>
  /// The grid of each of the four views, as the Grid page of Document Properties sets it,
  /// recorded before the layout is restored and set again afterwards. Restoring the
  /// four-view layout gives every view Rhino's default grid and shows a hidden grid again.
  /// </summary>
  public sealed class ViewGrids
  {
    readonly Dictionary<string, Grid> grids = new Dictionary<string, Grid>(StringComparer.OrdinalIgnoreCase);

    // The grid for a view that was closed: that of the first view that was open, taken
    // in the order Top, Front, Right, Perspective.
    Grid fallback;

    /// <summary>Records the grid of whichever of the four views exist now.</summary>
    public static ViewGrids Capture(RhinoDoc doc)
    {
      var captured = new ViewGrids();
      var views = ViewLayout.FindFourViews(doc, true);
      captured.Remember("Top", views.Top);
      captured.Remember("Front", views.Front);
      captured.Remember("Right", views.Right);
      captured.Remember("Perspective", views.Perspective);
      return captured;
    }

    /// <summary>
    /// Gives each view the grid recorded for it. A view that did not exist when the grids
    /// were recorded gets the grid of the first view that did.
    /// </summary>
    public void Apply(FourViews views)
    {
      Restore("Top", views.Top);
      Restore("Front", views.Front);
      Restore("Right", views.Right);
      Restore("Perspective", views.Perspective);
    }

    void Remember(string name, RhinoView view)
    {
      if (view == null)
        return;

      var grid = Grid.Read(view.MainViewport);
      grids[name] = grid;
      if (fallback == null)
        fallback = grid;
    }

    void Restore(string name, RhinoView view)
    {
      if (view == null)
        return;
      if (!grids.TryGetValue(name, out var grid))
        grid = fallback;
      if (grid == null)
        return;

      var viewport = view.MainViewport;
      if (!grid.Equals(Grid.Read(viewport)))
        grid.WriteTo(viewport);
    }

    // The grid settings of one view. The spacing, line count, major line frequency and
    // depth buffering belong to the construction plane; whether the grid, its axes and the
    // world axes icon show belongs to the viewport.
    sealed class Grid : IEquatable<Grid>
    {
      double spacing;
      double snapSpacing;
      int lineCount;
      int thickLineFrequency;
      bool depthBuffered;
      bool showGrid;
      bool showAxes;
      bool showWorldAxes;

      public static Grid Read(RhinoViewport viewport)
      {
        var cplane = viewport.GetConstructionPlane();
        return new Grid
        {
          spacing = cplane.GridSpacing,
          snapSpacing = cplane.SnapSpacing,
          lineCount = cplane.GridLineCount,
          thickLineFrequency = cplane.ThickLineFrequency,
          depthBuffered = cplane.DepthBuffered,
          showGrid = viewport.ConstructionGridVisible,
          showAxes = viewport.ConstructionAxesVisible,
          showWorldAxes = viewport.WorldAxesVisible,
        };
      }

      // Sets the grid on the viewport's current construction plane, keeping its plane and
      // name. SetConstructionPlane adds no history entry, so UndoCPlane is unchanged.
      public void WriteTo(RhinoViewport viewport)
      {
        var cplane = viewport.GetConstructionPlane();
        cplane.GridSpacing = spacing;
        cplane.SnapSpacing = snapSpacing;
        cplane.GridLineCount = lineCount;
        cplane.ThickLineFrequency = thickLineFrequency;
        cplane.DepthBuffered = depthBuffered;
        viewport.SetConstructionPlane(cplane);
        viewport.ConstructionGridVisible = showGrid;
        viewport.ConstructionAxesVisible = showAxes;
        viewport.WorldAxesVisible = showWorldAxes;
      }

      public bool Equals(Grid other)
        => other != null
          && spacing == other.spacing
          && snapSpacing == other.snapSpacing
          && lineCount == other.lineCount
          && thickLineFrequency == other.thickLineFrequency
          && depthBuffered == other.depthBuffered
          && showGrid == other.showGrid
          && showAxes == other.showAxes
          && showWorldAxes == other.showWorldAxes;

      public override bool Equals(object obj) => Equals(obj as Grid);

      public override int GetHashCode() => spacing.GetHashCode() ^ lineCount ^ (thickLineFrequency << 8);
    }
  }
}
