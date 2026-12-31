codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
#region MyRegion
            MyDate,
#endregion
            1)|];
    end;
}
