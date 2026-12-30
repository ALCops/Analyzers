enum 50100 MyEnum
{
    Extensible = true;
    value(0; MyValue) { }
}

enumextension 50100 MyEnumExtension extends MyEnum
{
    value(50100; MyExtensionValue) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyVariable: Enum MyEnum;
    begin
        MyVariable := MyVariable::[|myextensionvalue|];
        MyVariable := Enum::MyEnum::[|MYEXTENSIONVALUE|];
    end;
}