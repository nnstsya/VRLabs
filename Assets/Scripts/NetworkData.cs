using System;

[Serializable]
public class SensorReading
{
    public string id;
    public string name;
    public float value;
    public string unit;
    public float min;
    public float max;
}

[Serializable]
public class SensorResponse
{
    public string workshop;
    public string time;
    public SensorReading[] sensors;
    public int reports_received;
    public string last_report;
}

[Serializable]
public class WizardReport
{
    public string session_id;
    public string operator_id;
    public string operator_name;
    public string scene;
    public string started_at;
    public string finished_at;
    public double duration_sec;
    public int total;
    public int correct;
    public int mistakes;
    public int[] mistake_questions;
    public bool passed;
}

[Serializable]
public class ReportResponse
{
    public string status;
    public int id;
    public string received_at;
}
