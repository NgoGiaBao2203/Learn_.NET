// Decompiled with JetBrains decompiler
// Type: Bmi.BmiCalculator
// Assembly: Bmi, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: B1F10C3E-852B-4D9D-9DAB-9FC8333A408A
// Assembly location: D:\Csharp\Session02-Language\You\Bmi\bin\Debug\net8.0\Bmi.dll
// XML documentation location: D:\Csharp\Session02-Language\You\Bmi\bin\Debug\net8.0\Bmi.xml

using System;

#nullable disable
namespace Bmi;

/// <summary>
/// Class này cung cấp các hàm để tính chỉ số BMI của 1 cá nhân bất kì dựa trên chiều cao và cân nặng đồng thời cảnh báo mập ốm
/// </summary>
public class BmiCalculator
{
  public static void PrintBmiMessage()
  {
    Console.WriteLine("BMI stands for Body Mass Index - Chỉ số khối của cơ thể...");
  }

  /// <summary>
  /// Hàm này trả về chỉ số Bmi dựa trên cân nặng và chiều cao. Bmi trong khoảng 18.8-24.9 bạn chuẩn form
  /// </summary>
  /// <param name="weight">Cân nặng đo bằng Kg</param>
  /// <param name="height">Chiều cao đo bằng m</param>
  /// <returns></returns>
  public static double GetBmi(double weight, double height) => weight / (height * height);
}
