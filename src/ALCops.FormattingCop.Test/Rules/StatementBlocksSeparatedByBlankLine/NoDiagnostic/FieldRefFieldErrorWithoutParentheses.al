codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyFieldRef: FieldRef)
    begin
        Message('Start');
        [|MyFieldRef|].FieldError;
    end;
}
