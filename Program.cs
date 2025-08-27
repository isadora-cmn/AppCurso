using ExemploExplorando.Models;
using System.Globalization;
using Newtonsoft.Json;










                    //FORMATO JSON
// Venda v1 = new Venda(1, "Material de escritorio", 25.00M);

// string serializado = JsonConvert.SerializeObject(v1,Formatting.Indented);


// Console.WriteLine(serializado);




                                    //TUPLAS 

// (int, string, string, decimal ) tupla = (1,"Isa","neves", 1.55M);

// Console.WriteLine($"Id : {tupla.Item1}");
// Console.WriteLine($"Nome : {tupla.Item2}");
// Console.WriteLine($"Sobrenome : {tupla.Item3}");
// Console.WriteLine($"Altura: {tupla.Item4}");


                    //dATA E HORA
// DateTime data = DateTime.Now;
// Console.WriteLine(data.ToString("dd/MM/yyyy HH:mm"));


                //VALOR MONETARIOS

// decimal valorMonetario = 82.40M;

// Console.WriteLine($"{valorMonetario:C}");




// string numero1 = "10";
// string numero2 = "20";


// string resultado = numero1 + numero2;


// Console.WriteLine(resultado);




                //PROPRIEDADES
// Pessoa p1 = new Pessoa(nome: "Isa" , sobrenome:"neves");
// Pessoa p2 = new Pessoa(nome:"Fatima",sobrenome:"SOuza");



// Curso cursoDeIngles = new Curso();
// cursoDeIngles.Nome = "Ingles";
// cursoDeIngles.Alunos = new List<Pessoa>();

// cursoDeIngles.AdicionarAluno(p1);
// cursoDeIngles.AdicionarAluno(p2);
// cursoDeIngles.ListarAlunos();

















// Pessoa p1 = new Pessoa();
// p1.Nome = "Isa";
// p1.Sobrenome = "Neves";
// p1.Idade = 18;
// p1.Apresentar();
