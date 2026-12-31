codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
#if CLEAN25
            Today(),
#endif
            MyDate,
            1)|];
    end;
}
