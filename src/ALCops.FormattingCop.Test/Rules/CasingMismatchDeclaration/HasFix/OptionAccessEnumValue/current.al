enum 50100 MyEnum
{
    value(0; "My Value") { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyVariable: Enum MyEnum;
    begin
        MyVariable := MyVariable::[|"MY VALUE"|];
    end;
}