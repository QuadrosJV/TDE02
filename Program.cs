Console.WriteLine("Digite um primeiro numero: ");
double num1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Digite seu segundo numero: ");
double num2 = Convert.ToDouble(Console.ReadLine());

double soma = num1 + num2;
double subtraçao = num1 - num2;
double multiplicação = num1 * num2;
double divisão = num1 / num2;

string resultConcatenado = "A soma é: " + soma + "!";
string resultInterpolados = $"A subtração é = {subtraçao} ";
string resultInterpolado = $"A multiplicação é = {multiplicação} ";
string resulPlaceHolder = String.Format("A divisão é = {0} ", divisão);
string resultPlaceHolders = String.Format("A soma é = {0}\n A subtração é = {1}", soma, subtraçao);

Console.WriteLine(resultConcatenado);
Console.WriteLine(resultInterpolados);
Console.WriteLine(resultInterpolado);
Console.WriteLine(resulPlaceHolder);
Console.WriteLine(resultPlaceHolders);
