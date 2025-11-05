namespace CetCalculator;

public partial class MainPage : ContentPage
{
    private int result = 0;
    private int firstNumber = 0; 
    private string selectedOperator = string.Empty;
    
    public MainPage()
    {
        InitializeComponent();
    }

    private void Operator_Clicked(object operation, EventArgs e)
    {
        var button = operation as Button;
        firstNumber = Convert.ToInt32(InputEntry.Text);
        
        selectedOperator = button.StyleId;
        InputEntry.Text = string.Empty;
    }
    private void OnClicked(object equal, EventArgs e) 
    {
        int secondNumber = Convert.ToInt32(InputEntry.Text);

   
        switch (selectedOperator)
        {
            case "+":
                result = firstNumber + secondNumber;
                break;
            case "-":
                result = firstNumber - secondNumber;
                break;
            case "*":
                result = firstNumber * secondNumber;
                break;
            case "/":
                
                if (secondNumber == 0)
                {
                    Result.Text = "Hata: Bir Sayı Sıfıra Bölünemez!";
                    ResetCalculationState();
                    return;
                }
                result = firstNumber / secondNumber;
                break;
          
        }


        Result.Text = $"Sonuç: {result.ToString()}";
        
        ResetCalculationState();
    }


    private void ResetCalculationState()
    {
        result = 0;
        firstNumber = 0;
        selectedOperator = string.Empty;
        InputEntry.Text = string.Empty; 
    }
}