codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#pragma warning disable AL0432
        MyInteger := MyDate.Day();
#pragma warning restore AL0432
    end;
}
