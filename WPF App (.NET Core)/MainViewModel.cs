using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace WpfDrawingApp
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseHelper _db;
        private bool _isDrawing;

        public ObservableCollection<Point> CurrentLinePoints { get; } = new();

        private double _totalLength;
        public double TotalLength
        {
            get => _totalLength;
            set { _totalLength = value; OnPropertyChanged(); }
        }

        public ICommand ClearCanvasCommand { get; }

        public MainViewModel()
        {
            _db = new DatabaseHelper();
            ClearCanvasCommand = new RelayCommand(_ => ClearCanvas());

            // Загружаем общую длину при старте
            TotalLength = _db.GetTotalLengthFromDb();
        }

        // Вызывается из View при MouseLeftButtonDown
        public void StartDrawing(Point startPoint)
        {
            _isDrawing = true;
            CurrentLinePoints.Clear();
            CurrentLinePoints.Add(startPoint);
        }

        // Вызывается из View при MouseMove
        public void AddPoint(Point point)
        {
            if (_isDrawing)
            {
                CurrentLinePoints.Add(point);
            }
        }

        // Вызывается из View при MouseLeftButtonUp
        public void FinishDrawing()
        {
            if (!_isDrawing || CurrentLinePoints.Count < 2)
            {
                _isDrawing = false;
                return;
            }

            _isDrawing = false;

            // 1. Считаем длину нарисованного отрезка
            double segmentLength = CalculateLength(CurrentLinePoints);

            // 2. Сохраняем в БД
            _db.SaveLineSegment(segmentLength);

            // 3. Получаем обновленную общую длину из БД средствами SQL
            TotalLength = _db.GetTotalLengthFromDb();

            // 4. Очищаем текущую коллекцию для следующего рисования
            CurrentLinePoints.Clear();
        }

        private void ClearCanvas()
        {
            CurrentLinePoints.Clear();
            _isDrawing = false;
            // Если по заданию очистка холста должна обнулять и БД, раскомментируйте:
            // _db.ClearDatabase();
            // TotalLength = 0;
        }

        private double CalculateLength(ObservableCollection<Point> points)
        {
            double length = 0;
            for (int i = 1; i < points.Count; i++)
            {
                double dx = points[i].X - points[i - 1].X;
                double dy = points[i].Y - points[i - 1].Y;
                length += Math.Sqrt(dx * dx + dy * dy);
            }
            return length;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}