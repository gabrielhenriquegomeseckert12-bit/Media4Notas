Console.WriteLine("-- Média --");

Console.WriteLine("Digite suas notas abaixo:\nDigite somente notas entre 0 e 10");

double medias = 0;

// Recebendo notas do usuário
double nota1 =0,nota2 =0,nota3 =0,nota4 =0;

ValidarNota("primeira", out nota1);
ValidarNota("segunda", out nota2);
ValidarNota("terceira", out nota3);
ValidarNota("quarta", out nota4);


// Calculando a média aritmética das notas
medias = (nota1 + nota2 + nota3 + nota4) / 4;
    Console.WriteLine($"Você ficou com média: {medias}");

    //Verificando se o aluno foi reprovado
    if (medias < 5)
    {
        Console.WriteLine("Você foi reprovado...");

    
    }

    else if (medias == 5 && medias <= 6)
    {
        Console.WriteLine("Você está de recuperação...");
        

    }

    else if (medias > 6 && medias <= 10)
    {
        Console.WriteLine("Você foi aprovado..");
    }        
   

static bool ValidarNota(string numeracaoNota, out double nota)
{
    bool notaValida = false;
    nota = 0;

    while (!notaValida)
    {
        Console.Write($"Digite a {numeracaoNota} nota: ");
        notaValida = double.TryParse(Console.ReadLine(), out nota);

        if(!notaValida || (nota < 0 || nota > 10))
        {
            Console.WriteLine("Nota inválida! Digite um valor entre 0 e 10.");
            notaValida = false;
        }
    }

    return notaValida;
}