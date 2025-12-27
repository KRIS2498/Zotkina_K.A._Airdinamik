using UnityEngine;

public class KartTelemetry : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KartController _kartController;
    [SerializeField] private KartEngine _kartEngine;

    [Header("Display Settings")]
    [SerializeField] private bool _showTelemetry = true;
    [SerializeField] private int _fontSize = 16;
    [SerializeField] private Color _textColor = Color.white;
    [SerializeField] private Color _headerColor = Color.yellow;

    // Данные телеметрии
    private struct TelemetryData
    {
        public float speedMps;
        public float speedKph;
        public float rpm;
        public float engineTorque;
        public float rearAxleFx;
        public float frontAxleFy;
        public float[] wheelLatV; // Боковые скорости колес (FL, FR, RL, RR)
        public float throttle;
        public float smoothedThrottle;
        public float steer;
        public float revLimiterFactor;
        public float forwardSpeed;
    }

    private TelemetryData _currentData;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        // Автоматически находим компоненты, если не установлены в инспекторе
        if (_kartController == null)
            _kartController = GetComponent<KartController>();

        if (_kartEngine == null && _kartController != null)
        {
            // Получаем ссылку на двигатель через KartController
            var engineField = typeof(KartController).GetField("_engine",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (engineField != null)
                _kartEngine = (KartEngine)engineField.GetValue(_kartController);
        }

        _rigidbody = GetComponent<Rigidbody>();
        _currentData.wheelLatV = new float[4];
    }

    private void Update()
    {
        if (!_showTelemetry) return;

        UpdateTelemetryData();
    }

    private void UpdateTelemetryData()
    {
        if (_rigidbody == null) return;

        // 1. Скорость
        Vector3 velocity = _rigidbody.velocity;
        _currentData.speedMps = velocity.magnitude;
        _currentData.speedKph = _currentData.speedMps * 3.6f;

        // 2. RPM и Torque из двигателя
        if (_kartEngine != null)
        {
            _currentData.rpm = _kartEngine.CurrentRpm;
            _currentData.engineTorque = _kartEngine.CurrentTorque;
            _currentData.smoothedThrottle = _kartEngine.SmoothedThrottle;
            _currentData.revLimiterFactor = _kartEngine.RevLimiterFactor;
        }

        // 3. Получаем данные из KartController через рефлексию
        GetKartControllerData();

        // 4. Forward speed
        _currentData.forwardSpeed = Vector3.Dot(velocity, transform.forward);
    }

    private void GetKartControllerData()
    {
        if (_kartController == null) return;

        // Используем рефлексию для доступа к приватным полям KartController
        var controllerType = typeof(KartController);

        // Получаем поле _throttleInput
        var throttleField = controllerType.GetField("_throttleInput",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (throttleField != null)
            _currentData.throttle = (float)throttleField.GetValue(_kartController);

        // Получаем поле _steerInput
        var steerField = controllerType.GetField("_steerInput",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (steerField != null)
            _currentData.steer = (float)steerField.GetValue(_kartController);

        // Получаем поле _totalRearFx (если оно есть)
        var rearFxField = controllerType.GetField("_totalRearFx",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (rearFxField != null)
            _currentData.rearAxleFx = (float)rearFxField.GetValue(_kartController);

        // Получаем поле _totalFrontFy (если оно есть)
        var frontFyField = controllerType.GetField("_totalFrontFy",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (frontFyField != null)
            _currentData.frontAxleFy = (float)frontFyField.GetValue(_kartController);

        // Получаем поле _wheelLatV
        var wheelLatVField = controllerType.GetField("_wheelLatV",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (wheelLatVField != null)
            _currentData.wheelLatV = (float[])wheelLatVField.GetValue(_kartController);
    }

    private void OnGUI()
    {
        if (!_showTelemetry) return;

        // Создаем стили
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = _fontSize;
        style.normal.textColor = _textColor;
        style.fontStyle = FontStyle.Bold;

        GUIStyle headerStyle = new GUIStyle(style);
        headerStyle.normal.textColor = _headerColor;
        headerStyle.fontSize = _fontSize + 2;

        // Начинаем отрисовку
        GUILayout.BeginArea(new Rect(10, 10, 450, 550));

        // Заголовок
        GUILayout.Label("=== KART TELEMETRY ===", headerStyle);
        GUILayout.Space(5);

        // 1. Скорость
        GUILayout.Label($"Speed: {_currentData.speedMps:F2} m/s ({_currentData.speedKph:F1} km/h)", style);

        // 2. RPM
        GUILayout.Label($"RPM: {_currentData.rpm:F0}", style);

        // 3. Текущий момент двигателя
        GUILayout.Label($"Engine Torque: {_currentData.engineTorque:F2} Nm", style);

        // 4. Суммарная продольная сила задней оси
        GUILayout.Label($"Rear Axle Fx: {_currentData.rearAxleFx:F2} N", style);

        // 5. Суммарная боковая сила передней оси
        GUILayout.Label($"Front Axle Fy: {_currentData.frontAxleFy:F2} N", style);

        // 6. Боковые скорости колес
        GUILayout.Label("Wheel Lateral Velocities:", style);
        if (_currentData.wheelLatV != null && _currentData.wheelLatV.Length >= 4)
        {
            GUILayout.Label($"  FL: {_currentData.wheelLatV[0]:F3} m/s", style);
            GUILayout.Label($"  FR: {_currentData.wheelLatV[1]:F3} m/s", style);
            GUILayout.Label($"  RL: {_currentData.wheelLatV[2]:F3} m/s", style);
            GUILayout.Label($"  RR: {_currentData.wheelLatV[3]:F3} m/s", style);
        }

        GUILayout.Space(10);

        // Дополнительная информация
        GUILayout.Label("=== Additional Info ===", headerStyle);
        GUILayout.Label($"Throttle: {_currentData.throttle:F2} ({_currentData.smoothedThrottle:F2})", style);
        GUILayout.Label($"Steer: {_currentData.steer:F2}", style);
        GUILayout.Label($"Rev Limiter: {_currentData.revLimiterFactor:P0}", style);
        GUILayout.Label($"Forward Speed: {_currentData.forwardSpeed:F2} m/s", style);

        // Кнопка для скрытия/показа телеметрии
        GUILayout.Space(10);
        if (GUILayout.Button("Toggle Telemetry", GUILayout.Height(30)))
        {
            _showTelemetry = !_showTelemetry;
        }

        GUILayout.EndArea();
    }

    // Публичные методы для доступа к данным телеметрии (если нужны другим скриптам)
    public float GetSpeedMps() => _currentData.speedMps;
    public float GetSpeedKph() => _currentData.speedKph;
    public float GetRPM() => _currentData.rpm;
    public float GetEngineTorque() => _currentData.engineTorque;
    public float GetRearAxleFx() => _currentData.rearAxleFx;
    public float GetFrontAxleFy() => _currentData.frontAxleFy;
    public float[] GetWheelLateralVelocities() => _currentData.wheelLatV;

    public void ToggleTelemetry() => _showTelemetry = !_showTelemetry;
}