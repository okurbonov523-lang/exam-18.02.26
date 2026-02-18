// 1
// ООП ЧИСТ?
// ООП ин обьекте стили код нависи аст ки кодро фахмотар ва осонтар мекунад.

// 2
// класс чист? фарки байни класс ва обьект чи аст?
// класс накшаи обьектай. Обьект ончизест ки бо воситаи накша сохтагианш.

// 3
// Fields and properties
// fileds тагиребандае ки мо дар даруни класс месозем
// properti рохе мебошад ки мо маьлумотро дохил мекунем ва маьлумотро мегирем

// 4
// конструктор чист?
// завод барои баровардани обьектхо.

// 5
// инкапсуляция чист?
// инкапсуляция барои контрол кардани маьлумотхо бо воситаи метод.

// 6
// аксес модифайрс ин public, private and protected.


// 8
using exam2;
using System;
using System.Collections.Generic;


Post[] posts=new Post[5];
posts[0] = new Post("Kuhna", "Talimi");
posts[1] = new Post("Kuhna1", "Talimi1");
posts[2] = new Post("Kuhna2", "Talimi2");
posts[3] = new Post("Kuhna3", "Talimi3");
posts[4] = new Post("Kuhna4", "Talimi4");


foreach(var b in posts)
{
  b.GetInfo();

}

