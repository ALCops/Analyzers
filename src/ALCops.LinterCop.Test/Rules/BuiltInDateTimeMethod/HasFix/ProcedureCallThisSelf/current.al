codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(this.GetDate(1), 1)|];
    end;

    procedure GetDate(MyParameter: Integer): Date
    begin
    end;
}
