codeunit 50100 MyCodeunit
{
    trigger OnRun()
    var
        IsHandled: Boolean;
    begin
        OnCodeunitRun(IsHandled);
    end;

    [IntegrationEvent(false, false)]
    local procedure OnCodeunitRun(var IsHandled: Boolean)
    begin
    end;
}

codeunit 50101 MySubscriber
{
    [EventSubscriber(ObjectType::Codeunit, Codeunit::MyCodeunit, OnCodeunitRun, '', false, false)]
    local procedure OnCodeunitRun_MyCodeunit(var IsHandled: Boolean)
    var
        i: Integer;
    begin
        if IsHandled then
            exit;

        if MyProcedure() then begin
            [|IsHandled := MyProcedure();|]
            MyVarProcedure(1, [|IsHandled|]);
        end else
            [|IsHandled := MyProcedure();|]

        case i of
            1:
                [|IsHandled := MyProcedure();|]
            else
                [|IsHandled := MyProcedure();|]
        end;

        for i := 1 to 2 do
            [|IsHandled := MyProcedure();|]

        repeat
            [|IsHandled := MyProcedure();|]
        until MyProcedure();
    end;

    local procedure MyProcedure(): Boolean;
    begin
    end;

    local procedure MyVarProcedure(Value: Integer; var Param: Boolean)
    begin
        Param := false;
    end;
}