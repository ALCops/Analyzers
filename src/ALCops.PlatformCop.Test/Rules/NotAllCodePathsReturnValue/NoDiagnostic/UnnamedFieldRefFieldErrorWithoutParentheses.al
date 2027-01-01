codeunit 50100 MyCodeunit
{
    procedure [|Compute|](Input: Integer): Integer
    var
        MyFieldRef: FieldRef;
    begin
        if Input = 1 then
            exit(10);

        MyFieldRef.FieldError;
    end;
}
