codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyInteger: Integer;
    begin
        MyInteger := this.GetDate(1).Day();
    end;

    procedure GetDate(MyParameter: Integer): Date
    begin
    end;
}
