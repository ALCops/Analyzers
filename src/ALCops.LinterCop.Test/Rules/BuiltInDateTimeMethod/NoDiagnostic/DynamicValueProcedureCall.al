codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyLibrary: Codeunit MyLibrary;
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(MyLibrary.GetVariant())|];
        MyInteger := [|Date2DMY(MyLibrary.GetFieldRef().Value(), 1)|];
        MyDate := [|DT2Date(GetVariant())|];
        MyInteger := [|Date2DMY(GetFieldRef().Value(), 1)|];
    end;

    procedure GetVariant(): Variant
    begin
    end;

    procedure GetFieldRef(): FieldRef
    begin
    end;
}

codeunit 50101 MyLibrary
{
    procedure GetVariant(): Variant
    begin
    end;

    procedure GetFieldRef(): FieldRef
    begin
    end;
}
