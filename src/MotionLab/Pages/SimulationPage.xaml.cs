using System.Globalization;
namespace MotionLab.Pages;

public partial class SimulationPage : ContentPage
{
    private static readonly string[] Balls =
        { "Flummi", "Basketball", "Tennisball", "Fußball", "Volleyball", "Stahlkugel", "Medizinball" };

    private static readonly string[] Surfaces = { "Beton", "Holz", "Rasen", "Teppich" };

    // Zeilen = Ball, Spalten = Untergrund (Beton, Holz, Rasen, Teppich)
    private static readonly double[,] E =
    {
        { 0.88, 0.85, 0.55, 0.50 },  // Flummi
        { 0.80, 0.75, 0.45, 0.35 },  // Basketball
        { 0.75, 0.70, 0.50, 0.40 },  // Tennisball
        { 0.75, 0.70, 0.55, 0.40 },  // Fußball
        { 0.65, 0.60, 0.40, 0.30 },  // Volleyball
        { 0.70, 0.50, 0.20, 0.10 },  // Stahlkugel
        { 0.15, 0.12, 0.08, 0.05 }   // Medizinball
    };

    public SimulationPage()
    {
        InitializeComponent();
        BounceView.Drawable = new BounceDrawable();

        // Fill the pickers first and hook the events afterwards, so the initial
        // selection does not trigger UpdateE() several times.
        BallPicker.ItemsSource = Balls;
        SurfacePicker.ItemsSource = Surfaces;
        BallPicker.SelectedIndex = 0;
        SurfacePicker.SelectedIndex = 0;

        BallPicker.SelectedIndexChanged += OnPickerChanged;
        SurfacePicker.SelectedIndexChanged += OnPickerChanged;
        UpdateE();
    }

    private void OnPickerChanged(object? sender, EventArgs e) => UpdateE();

    private void UpdateE()
    {
        int ball = BallPicker.SelectedIndex;
        int surface = SurfacePicker.SelectedIndex;
        if (ball < 0 || surface < 0) return;

        EEntry.Text = E[ball, surface].ToString("0.00", CultureInfo.InvariantCulture);
    }

    // Nur Deko-Zeichnung der Sprungkurve (noch keine Funktion)
    // Optimiert: Farben/Arrays sind statisch, die Kurven werden nur neu berechnet,
    // wenn sich die Größe ändert (statt bei jedem Zeichnen neu zu allozieren).
    private sealed class BounceDrawable : IDrawable
    {
        private static readonly Color Blue = Color.FromArgb("#2c84e0");
        private static readonly float[] DashPattern = { 4, 4 };
        private static readonly float[] Xs = { 0.06f, 0.30f, 0.52f, 0.74f, 0.92f };
        private static readonly float[] Hs = { 0.65f, 0.1f, 0.35f, 0.05f, 0.18f };

        private readonly PathF[] _paths = new PathF[4];
        private readonly PointF[] _points = new PointF[5];
        private float _cachedWidth = -1, _cachedHeight = -1;

        private void Rebuild(float width, float height)
        {
            for (int i = 0; i < Xs.Length; i++)
                _points[i] = new PointF(Xs[i] * width, height - 6 - Hs[i] * (height - 20));

            for (int i = 0; i < 4; i++)
            {
                float x0 = _points[i].X, y0 = _points[i].Y;
                float x1 = _points[i + 1].X, y1 = _points[i + 1].Y;
                var path = new PathF();
                path.MoveTo(x0, y0);
                path.CurveTo(x0 + (x1 - x0) * 0.4f, y0 - 10, x0 + (x1 - x0) * 0.6f, y1 - 10, x1, y1);
                _paths[i] = path;
            }

            _cachedWidth = width;
            _cachedHeight = height;
        }

        public void Draw(ICanvas canvas, RectF r)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            if (r.Width != _cachedWidth || r.Height != _cachedHeight)
                Rebuild(r.Width, r.Height);

            canvas.StrokeColor = Colors.Gray; canvas.StrokeSize = 1;
            canvas.DrawLine(0, r.Height - 6, r.Width, r.Height - 6);

            canvas.StrokeColor = Blue; canvas.StrokeDashPattern = DashPattern;
            for (int i = 0; i < 4; i++)
                canvas.DrawPath(_paths[i]);

            canvas.StrokeDashPattern = null; canvas.FillColor = Blue;
            for (int i = 0; i < _points.Length; i++)
                canvas.FillCircle(_points[i].X, _points[i].Y, 6);
        }
    }
}
