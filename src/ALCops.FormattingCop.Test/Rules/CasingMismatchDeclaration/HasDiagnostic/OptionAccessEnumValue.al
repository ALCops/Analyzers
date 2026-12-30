namespace MyNs;

enum 50100 MyEnum
{
    value(0; MyValue) { }
    value(1; "Other Value") { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyParameter: Enum MyEnum)
    var
        MyVariable: Enum MyEnum;
        MyArray: array[2] of Enum MyEnum;
        i: Integer;
    begin
        MyVariable := Enum::[|myenum|]::[|myvalue|];
        MyVariable := Enum::[|myns|].[|MYENUM|]::[|MYVALUE|];
        MyVariable := [|myns|].[|MYenum|]::[|myValue|];
        MyVariable := [|myenum|]::[|"other value"|];
        MyVariable := [|myvariable|]::[|Myvalue|];
        MyVariable := [|myparameter|]::[|MYvalue|];
        MyVariable := [|myarray|][1]::[|mYvalue|];
        MyVariable := [|getvalue|]()::[|myVALUE|];
        i := MyEnum::[|"OTHER VALUE"|].AsInteger();
        MyVariable := Enum::[|MYENUM|].FromInteger(1);
        case MyVariable of
            MyEnum::[|"other Value"|]:
                i := 1;
        end;
    end;

    local procedure GetValue(): Enum MyEnum
    begin
    end;
}