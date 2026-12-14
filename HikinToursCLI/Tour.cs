using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Tour
{
    public string Name { get; set; }
    public string Mountain { get; set; }
    public DateTime Date { get; set; }
    public double Distance { get; set; }
    public int Climb { get; set; }
    public int Participants { get; set; }
    public string Guide { get; set; }
    public Tour(string line)
    {
        string[] parts = line.Split(',');
        Name = parts[0];
        Mountain = parts[1];
        Date = DateTime.Parse(parts[2]);
        Distance = double.Parse(parts[3], CultureInfo.InvariantCulture);
        Climb = int.Parse(parts[4]);
        Participants = int.Parse(parts[5]);
        Guide = parts[6];
    }
    public override string ToString()
    {
        return $"{Name} ({Mountain}), {Date:yyyy.MM.dd.}, {Distance:0.0} km, {Climb} m szint, {Participants} fő, túravezető: {Guide}";
    }
}