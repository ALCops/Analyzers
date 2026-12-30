enum 50100 MyEnum
{
    value(0; Open) { }
    value(1; Released) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyVariable: Enum MyEnum;
        i: Integer;
    begin
        i := MyVariable::[|released|].[|asinteger|];
        i := MyEnum::Open.[|ASINTEGER|];
    end;
}