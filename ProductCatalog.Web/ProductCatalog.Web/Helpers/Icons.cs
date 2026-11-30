using Microsoft.AspNetCore.Html;

namespace ProductCatalog.Web.Helpers;

/// <summary>
/// Small inline SVG icons (24x24, stroke based). Using inline SVG means the app needs no
/// external icon library or internet connection for its icons.
/// </summary>
public static class Icons
{
    private static HtmlString Svg(string inner)
    {
        return new HtmlString(
            "<svg class=\"icon\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" width=\"18\" height=\"18\" " +
            "fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" " +
            "aria-hidden=\"true\">" + inner + "</svg>");
    }

    public static readonly HtmlString Home = Svg("<path d=\"M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z\"/><polyline points=\"9 22 9 12 15 12 15 22\"/>");
    public static readonly HtmlString Package = Svg("<line x1=\"16.5\" y1=\"9.4\" x2=\"7.5\" y2=\"4.21\"/><path d=\"M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z\"/><polyline points=\"3.27 6.96 12 12.01 20.73 6.96\"/><line x1=\"12\" y1=\"22.08\" x2=\"12\" y2=\"12\"/>");
    public static readonly HtmlString Grid = Svg("<rect x=\"3\" y=\"3\" width=\"7\" height=\"7\"/><rect x=\"14\" y=\"3\" width=\"7\" height=\"7\"/><rect x=\"14\" y=\"14\" width=\"7\" height=\"7\"/><rect x=\"3\" y=\"14\" width=\"7\" height=\"7\"/>");
    public static readonly HtmlString Users = Svg("<path d=\"M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"9\" cy=\"7\" r=\"4\"/><path d=\"M23 21v-2a4 4 0 0 0-3-3.87\"/><path d=\"M16 3.13a4 4 0 0 1 0 7.75\"/>");
    public static readonly HtmlString User = Svg("<path d=\"M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2\"/><circle cx=\"12\" cy=\"7\" r=\"4\"/>");
    public static readonly HtmlString Activity = Svg("<polyline points=\"22 12 18 12 15 21 9 3 6 12 2 12\"/>");
    public static readonly HtmlString Search = Svg("<circle cx=\"11\" cy=\"11\" r=\"8\"/><line x1=\"21\" y1=\"21\" x2=\"16.65\" y2=\"16.65\"/>");
    public static readonly HtmlString Sliders = Svg("<line x1=\"4\" y1=\"21\" x2=\"4\" y2=\"14\"/><line x1=\"4\" y1=\"10\" x2=\"4\" y2=\"3\"/><line x1=\"12\" y1=\"21\" x2=\"12\" y2=\"12\"/><line x1=\"12\" y1=\"8\" x2=\"12\" y2=\"3\"/><line x1=\"20\" y1=\"21\" x2=\"20\" y2=\"16\"/><line x1=\"20\" y1=\"12\" x2=\"20\" y2=\"3\"/><line x1=\"1\" y1=\"14\" x2=\"7\" y2=\"14\"/><line x1=\"9\" y1=\"8\" x2=\"15\" y2=\"8\"/><line x1=\"17\" y1=\"16\" x2=\"23\" y2=\"16\"/>");
    public static readonly HtmlString Trash = Svg("<polyline points=\"3 6 5 6 21 6\"/><path d=\"M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6\"/><line x1=\"10\" y1=\"11\" x2=\"10\" y2=\"17\"/><line x1=\"14\" y1=\"11\" x2=\"14\" y2=\"17\"/><path d=\"M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2\"/>");
    public static readonly HtmlString Alert = Svg("<path d=\"M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z\"/><line x1=\"12\" y1=\"9\" x2=\"12\" y2=\"13\"/><line x1=\"12\" y1=\"17\" x2=\"12.01\" y2=\"17\"/>");
    public static readonly HtmlString X = Svg("<line x1=\"18\" y1=\"6\" x2=\"6\" y2=\"18\"/><line x1=\"6\" y1=\"6\" x2=\"18\" y2=\"18\"/>");
    public static readonly HtmlString Plus = Svg("<line x1=\"12\" y1=\"5\" x2=\"12\" y2=\"19\"/><line x1=\"5\" y1=\"12\" x2=\"19\" y2=\"12\"/>");
    public static readonly HtmlString Edit = Svg("<path d=\"M17 3a2.828 2.828 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5L17 3z\"/>");
    public static readonly HtmlString Eye = Svg("<path d=\"M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/>");
    public static readonly HtmlString ChevronLeft = Svg("<polyline points=\"15 18 9 12 15 6\"/>");
    public static readonly HtmlString ChevronRight = Svg("<polyline points=\"9 18 15 12 9 6\"/>");
    public static readonly HtmlString LogOut = Svg("<path d=\"M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4\"/><polyline points=\"16 17 21 12 16 7\"/><line x1=\"21\" y1=\"12\" x2=\"9\" y2=\"12\"/>");
    public static readonly HtmlString Tag = Svg("<path d=\"M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z\"/><line x1=\"7\" y1=\"7\" x2=\"7.01\" y2=\"7\"/>");
    public static readonly HtmlString Layers = Svg("<polygon points=\"12 2 2 7 12 12 22 7 12 2\"/><polyline points=\"2 17 12 22 22 17\"/><polyline points=\"2 12 12 17 22 12\"/>");
    public static readonly HtmlString Lock = Svg("<rect x=\"3\" y=\"11\" width=\"18\" height=\"11\" rx=\"2\" ry=\"2\"/><path d=\"M7 11V7a5 5 0 0 1 10 0v4\"/>");
    public static readonly HtmlString Shield = Svg("<path d=\"M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z\"/>");
    public static readonly HtmlString CheckCircle = Svg("<path d=\"M22 11.08V12a10 10 0 1 1-5.93-9.14\"/><polyline points=\"22 4 12 14.01 9 11.01\"/>");
    public static readonly HtmlString Clock = Svg("<circle cx=\"12\" cy=\"12\" r=\"10\"/><polyline points=\"12 6 12 12 16 14\"/>");
    public static readonly HtmlString Dollar = Svg("<line x1=\"12\" y1=\"1\" x2=\"12\" y2=\"23\"/><path d=\"M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6\"/>");
    public static readonly HtmlString Menu = Svg("<line x1=\"3\" y1=\"12\" x2=\"21\" y2=\"12\"/><line x1=\"3\" y1=\"6\" x2=\"21\" y2=\"6\"/><line x1=\"3\" y1=\"18\" x2=\"21\" y2=\"18\"/>");
    public static readonly HtmlString ArrowLeft = Svg("<line x1=\"19\" y1=\"12\" x2=\"5\" y2=\"12\"/><polyline points=\"12 19 5 12 12 5\"/>");
    public static readonly HtmlString Sliders2 = Svg("<line x1=\"4\" y1=\"6\" x2=\"20\" y2=\"6\"/><line x1=\"4\" y1=\"12\" x2=\"20\" y2=\"12\"/><line x1=\"4\" y1=\"18\" x2=\"20\" y2=\"18\"/>");
    public static readonly HtmlString Image = Svg("<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" ry=\"2\"/><circle cx=\"8.5\" cy=\"8.5\" r=\"1.5\"/><polyline points=\"21 15 16 10 5 21\"/>");
    public static readonly HtmlString Calendar = Svg("<rect x=\"3\" y=\"4\" width=\"18\" height=\"18\" rx=\"2\" ry=\"2\"/><line x1=\"16\" y1=\"2\" x2=\"16\" y2=\"6\"/><line x1=\"8\" y1=\"2\" x2=\"8\" y2=\"6\"/><line x1=\"3\" y1=\"10\" x2=\"21\" y2=\"10\"/>");
    public static readonly HtmlString PanelLeft = Svg("<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" ry=\"2\"/><line x1=\"9\" y1=\"3\" x2=\"9\" y2=\"21\"/>");
    public static readonly HtmlString Mail = Svg("<path d=\"M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z\"/><polyline points=\"22 6 12 13 2 6\"/>");

    /// <summary>Gets an icon by name (used by stat cards).</summary>
    public static HtmlString Get(string? name)
    {
        return name switch
        {
            "home" => Home,
            "package" => Package,
            "grid" => Grid,
            "users" => Users,
            "user" => User,
            "activity" => Activity,
            "tag" => Tag,
            "layers" => Layers,
            "shield" => Shield,
            "check" => CheckCircle,
            "clock" => Clock,
            "dollar" => Dollar,
            "alert" => Alert,
            "calendar" => Calendar,
            _ => Package
        };
    }

    /// <summary>The round logo mark used in the sidebar and on the login page.</summary>
    public static readonly HtmlString BrandMark = new HtmlString(
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 32 32\" width=\"34\" height=\"34\" aria-hidden=\"true\">" +
        "<circle cx=\"16\" cy=\"16\" r=\"16\" fill=\"#2f55d4\"/>" +
        "<g fill=\"#fff\">" +
        "<circle cx=\"10\" cy=\"10\" r=\"1.7\"/><circle cx=\"16\" cy=\"10\" r=\"1.7\"/><circle cx=\"22\" cy=\"10\" r=\"1.7\"/>" +
        "<circle cx=\"10\" cy=\"16\" r=\"1.7\"/><circle cx=\"16\" cy=\"16\" r=\"2.4\"/><circle cx=\"22\" cy=\"16\" r=\"1.7\"/>" +
        "<circle cx=\"10\" cy=\"22\" r=\"1.7\"/><circle cx=\"16\" cy=\"22\" r=\"1.7\"/><circle cx=\"22\" cy=\"22\" r=\"1.7\"/>" +
        "</g></svg>");
}
