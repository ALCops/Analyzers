namespace MyNs;

enum 50100 MyEnum
{
    value(0; MyValue) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyList: List of [Text];
    begin
        MyList := Enum::[|MyEnum|].[|Names|];
        MyList := Enum::[|MyNs|].[|MyEnum|].Names;
    end;
}