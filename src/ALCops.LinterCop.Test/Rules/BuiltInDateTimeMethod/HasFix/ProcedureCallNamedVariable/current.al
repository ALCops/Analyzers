codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyLibrary: Codeunit MyCodeunit;
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(MyLibrary.GetDate(1), 1)|];
    end;

    procedure GetDate(MyParameter: Integer): Date
    begin
    end;
}
