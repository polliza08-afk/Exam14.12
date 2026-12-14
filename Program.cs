// See https://aka.ms/new-console-template for more information
using MyApp.ViewModels; // namespace, у якому лежить PersonViewModel

var person = new PersonViewModel();

//Підписуємо на подію зміни властивості
person.PropertyChanged += (s, e) =>
    Console.WriteLine($"Змінилась властивість: {e.PropertyName}");

person.Name = "Іван"; //виведе зміни властивості Name
person.Age = 30; //виведе зміни властивості Age
person.Age = 30; //нічого не виведе, значення те саме