codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
#pragma warning disable AL0432
            MyDate,
#pragma warning restore AL0432
            1)|];
    end;
}
