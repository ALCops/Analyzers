codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyLibrary: Codeunit MyCodeunit;
        MyInteger: Integer;
    begin
        MyInteger := MyLibrary.GetDate(1).Day();
    end;

    procedure GetDate(MyParameter: Integer): Date
    begin
    end;
}
