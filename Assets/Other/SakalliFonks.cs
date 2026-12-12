using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class SakalliFonks : MonoBehaviour
{
    public int number1,number2;
    public int b;
    void Start()
    {
        Debug.Log(GetDigit(number1,number2));
        b=GetDigit(number1,number2);
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
             Debug.Log(GetDigit(number1,number2,1));
        }
        if(Keyboard.current.enterKey.isPressed)
        {
             Debug.Log(GetDigit(number1,number2));
        }
    }


    public int CeilByDigit(float number, int digit)
    {
        
         if (number == 0)
        return 0;

    int digitCount = Mathf.FloorToInt(Mathf.Log10(Mathf.Abs(number)));

    
    if (digit > digitCount)
        digit = digitCount;
     float multiplier = Mathf.Pow(10, digit);

    return Mathf.CeilToInt(number / multiplier) * (int)multiplier;
   
    }
     public int FloorByDigit(float number, int digit)
    {
        
          if (number == 0)
        return 0;

        int digitCount = Mathf.FloorToInt(Mathf.Log10(Mathf.Abs(number)));
        if (digit > digitCount)
        digit = digitCount;
        float multiplier = Mathf.Pow(10, digit);

    return Mathf.FloorToInt(number / multiplier) * (int)multiplier;
   
    }

    public int GetDigit(int number,int digit,int digitType=0)
    {
        int multiplier = (int)Mathf.Pow(10, digit);
        int digitValue = Mathf.Abs(number / multiplier) % 10;

        if (digitType == 0)
        return digitValue;

        if (digitType == 1)
        return digitValue * multiplier;

        return digitValue;
    }
}
