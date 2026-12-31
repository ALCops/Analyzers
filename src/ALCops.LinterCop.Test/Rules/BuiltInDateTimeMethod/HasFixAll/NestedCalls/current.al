codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY([|DT2Date(CreateDateTime(MyDate, 0T))|], 1)|];
    end;
}
