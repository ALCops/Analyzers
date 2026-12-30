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
        MyVariable := Enum::[|MyEnum|]::[|MyValue|];
        MyVariable := Enum::[|MyNs|].[|MyEnum|]::[|MyValue|];
        MyVariable := [|MyNs|].[|MyEnum|]::[|MyValue|];
        MyVariable := [|MyEnum|]::[|"Other Value"|];
        MyVariable := [|MyVariable|]::[|MyValue|];
        MyVariable := [|MyParameter|]::[|MyValue|];
        MyVariable := [|MyArray|][1]::[|MyValue|];
        MyVariable := [|GetValue|]()::[|MyValue|];
        i := MyEnum::[|"Other Value"|].AsInteger();
        MyVariable := Enum::[|MyEnum|].FromInteger(1);
        case MyVariable of
            MyEnum::[|"Other Value"|]:
                i := 1;
        end;
    end;

    local procedure GetValue(): Enum MyEnum
    begin
    end;
}