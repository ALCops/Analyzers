table 50100 MyTable
{
    fields
    {
        field(1; Quantity; Integer) { }
    }
}

codeunit 50100 MySubscriber
{
    [EventSubscriber(ObjectType::Table, Database::MyTable, OnAfterValidateEvent, [|quantity|], false, false)]
    local procedure HandleValidate()
    var
        quantity: Integer;
    begin
        quantity := 1;
    end;
}
