enum 50100 MyEnum
{
    value(0; Open) { }
    value(1; Released) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(RELEASED: Enum MyEnum)
    var
        MyVariable: Enum MyEnum;
        i: Integer;
    begin
        // The parameter has the name of the value, but is not what the name after `::` refers to.
        i := MyVariable::[|released|].AsInteger;
        i := MyEnum::[|open|].AsInteger;
        i := Enum::MyEnum::[|OPEN|].AsInteger;
    end;
}