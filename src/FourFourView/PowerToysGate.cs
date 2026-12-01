using System;
using Rhino.PlugIns;

namespace FourFourView
{
  /// <summary>
  /// Asks Rhino Power Toys, when it is installed, whether 44 View is switched on as one of
  /// its modules. 44 View has no reference to Power Toys and works the same without it: when
  /// Power Toys is not running, or anything goes wrong, the answer is yes.
  /// </summary>
  static class PowerToysGate
  {
    static readonly Guid PowerToysId = new Guid("8c34a4b4-9264-4637-9e3a-0a29aa8c2970");

    /// <summary>True unless Power Toys is running and reports this plugin as turned off.</summary>
    public static bool IsEnabled(Guid ownId)
    {
      try
      {
        var host = PlugIn.Find(PowerToysId);
        var api = host?.GetPlugInObject();
        var method = api?.GetType().GetMethod("IsModuleEnabled", new[] { typeof(string) });
        if (method == null)
          return true;
        return method.Invoke(api, new object[] { ownId.ToString("D") }) as bool? ?? true;
      }
      catch (Exception)
      {
        return true;
      }
    }
  }
}
