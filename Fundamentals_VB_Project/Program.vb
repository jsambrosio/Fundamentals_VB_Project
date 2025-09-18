Imports System

Module Program
    Sub Main(args As String())
        Dim n1 As Integer
        Dim n2 As Decimal
        Dim result As String

        Console.WriteLine("Enter your numbers:")
        n1 = Console.ReadLine()
        n2 = Console.ReadLine()

        result = CStr(n1 + n2)



        Console.WriteLine("The number is: " & result)
        Console.WriteLine("My number type is " & result.GetType().FullName)
    End Sub
End Module
