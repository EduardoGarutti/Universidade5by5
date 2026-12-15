using Universidade5by5.model;
using Universidade5by5.Repository;

var s = new Student(63653, "Anderson silva", "555555");

StudentRepository sr = new();

sr.InsertStudent(s);