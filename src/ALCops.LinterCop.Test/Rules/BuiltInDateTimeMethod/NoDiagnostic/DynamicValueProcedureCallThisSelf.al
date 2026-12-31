codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(this.GetVariant())|];
        MyInteger := [|Date2DMY(this.GetFieldRef().Value(), 1)|];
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
