using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Tests;

public class ManualTests
{
    // Uydurma sürücü: gerçek hiçbir seriye ait veri yoktur
    private const string Profile = """
        {"schema":1,"id":"deneme-x1","brand":"Deneme","series":"X1","description":"d","source":"s","factoryReset":"r","potValue":"p","faultContactNote":"n",
         "voltageClasses":[{"id":"230","name":"230","maxMotorVoltage":255}],
         "communication":{"factoryDefault":"9600","factorySlave":1,"connector":"RJ45","outputFrequencyRegister":"1","frequencyCommand":"f"},
         "parameters":[{"code":"01-20","role":"a","name":"Hızlanma","group":"ramp","address":"0x0114","decimals":1,"unit":"s","min":0,"max":600,"default":10},
                       {"code":"00-01","role":"b","name":"Kaynak","group":"command","min":0,"max":1,"options":[{"value":1,"key":"k","text":"Klemens"}]}],
         "terminals":[{"name":"MI1","role":"di1","kind":"digitalInput","description":"Giriş"},{"name":"SG+","role":"rs485Plus","kind":"rs485","description":"RS-485"}],
         "registers":[{"address":"0x2000","name":"Komut (yaz)","runCommand":true,"description":"d"},
                      {"address":"0x2100","name":"Arıza kodu (oku)","description":"d"},
                      {"address":"0x2103","name":"Çıkış frekansı (oku)","description":"d"}]}
        """;

    private const string Manual = """
        {"schema":1,"driveId":"deneme-x1","source":{"title":"Deneme kılavuzu","revision":"A","url":"https://example.com/x1.pdf"},
         "complete":true,"missing":[],
         "groups":[
           {"code":"00","name":"Sürücü","parameters":[
             {"code":"00-01","name":"Kaynak seçimi","range":"0–1","default":"0","runChange":null,"options":[{"value":"1","text":"Dış IŞIK girişi"}]},
             {"code":"00-20","name":"Uydurma","range":"modele göre","default":"modele göre","description":"01-20 ile ilgili","models":["X1-A"],"page":12}]},
           {"code":"01","name":"Temel","parameters":[
             {"code":"01-20","name":"Hızlanma süresi","range":"0.0–600.0","default":"10.0","unit":"s","address":"0x0114","runChange":true,"notes":["not"]}]}],
         "diagrams":[{"id":"main","title":"Ana devre","page":3,"notes":["Uzun bir açıklama notu; satıra sığmayacak kadar uzun yazılır ki alt satıra bölünsün ve üst üste binmesin, bir kez daha uzatılır."],
           "rows":[{"from":"R/L1","to":"Şebeke","via":"breaker","label":"Sigorta"},{"from":"S/L2","to":"Şebeke","via":"contactor"},
                   {"from":"B1","to":"B2","via":"resistor","label":"Fren direnci; gücü ve değeri kılavuzdaki tablodan seçilir, ısınacağı için panonun dışına ya da üstüne takılır"},
                   {"from":"MI1","to":"DCM","via":"contact"},{"from":"+24V","to":"S1","via":"bridge"},{"from":"AVI","to":"Pot","via":"pot"},
                   {"from":"RJ45 pin 5 (SG+) uzun klemens adı","to":"PLC A","via":"shield"},{"from":"RA","to":"Lamba","via":"relay"},{"from":"PE","to":"Toprak","via":"wire"}]}],
         "terminals":[{"name":"R/L1","section":"power","description":"Şebeke","rating":"230 V","page":4}],
         "addressing":"Grup üst bayt, sıra alt bayt; 0 tabanlı.",
         "registers":[{"section":"command","address":"0x2000","name":"Komut","access":"w","bits":[{"bit":"1-0","text":"dur / çalış"}]},
                      {"section":"monitor","address":"0x2103","name":"Frekans","access":"r","scale":"0.01","unit":"Hz"},
                      {"section":"fault","address":"0x2100","name":"Arıza","access":"rw"}],
         "faults":[{"code":"ocA","number":1,"name":"Aşırı akım","causes":["kısa devre"],"remedies":["kabloyu ölç"],"page":20}]}
        """;

    private static readonly DriveProfile Drive = DriveCatalog.ParseProfile(Profile);

    private static ManualCatalog Catalog(string? json, Action? onRead = null)
    {
        var files = new Dictionary<string, Func<string>>();
        if (json is not null) files["deneme-x1"] = () => { onRead?.Invoke(); return json; };
        return new ManualCatalog([Drive], files);
    }

    private static DriveManual Parse(string json) => ManualCatalog.Parse(json, [Drive]);

    private static string Change(string from, string to)
    {
        Assert.Contains(from, Manual, StringComparison.Ordinal);
        return Manual.Replace(from, to, StringComparison.Ordinal);
    }

    [Fact]
    public void Loads_on_demand_once()
    {
        var reads = 0;
        var catalog = Catalog(Manual, () => reads++);
        Assert.Equal(0, reads);
        var entry = catalog.For(Drive);
        Assert.Same(entry, catalog.For(Drive));
        Assert.Equal(1, reads);
        Assert.Equal(ManualStatus.Full, entry.Status);
    }

    [Fact]
    public void Terminals_registers_and_faults_are_read()
    {
        var m = Parse(Manual);
        Assert.Equal((TerminalSection.Power, "230 V"), (m.Terminals[0].Section, m.Terminals[0].Rating));
        Assert.Equal([RegisterAccess.W, RegisterAccess.R, RegisterAccess.Rw], m.Registers.Select(r => r.Access));
        Assert.Equal("1-0", m.Registers[0].Bits[0].Bit);
        Assert.Equal(("ocA", 1), (m.Faults[0].Code, m.Faults[0].Number!.Value));
        Assert.Null(m.Groups[0].Parameters[0].RunChange);
    }

    [Fact]
    public void Incomplete_file_is_partial()
    {
        var json = Change("\"complete\":true,\"missing\":[]", "\"complete\":false,\"missing\":[\"Grup 02\"]");
        Assert.Equal(ManualStatus.Partial, Catalog(json).For(Drive).Status);
    }

    [Theory]
    [InlineData("\"schema\":1", "\"schema\":2")]
    [InlineData("\"schema\":1", "\"schema\":1,\"extra\":1")]
    [InlineData("\"driveId\":\"deneme-x1\"", "\"driveId\":\"yok\"")]
    [InlineData("\"name\":\"Uydurma\"", "\"name\":\"\"")]
    [InlineData("\"code\":\"00-20\"", "\"code\":\"\"")]
    [InlineData("\"code\":\"00-20\"", "\"code\":\"00-01\"")]
    [InlineData("\"range\":\"modele göre\",", "")]
    [InlineData("\"address\":\"0x0114\"", "\"address\":\"114\"")]
    [InlineData("\"address\":\"0x0114\"", "\"address\":\"0x0115\"")]
    [InlineData("\"address\":\"0x2103\"", "\"address\":\"2103H\"")]
    [InlineData("\"code\":\"01-20\"", "\"code\":\"01-21\"")]
    [InlineData("\"missing\":[]", "\"missing\":[\"Grup 02\"]")]
    [InlineData("\"via\":\"pot\"", "\"via\":\"kablo\"")]
    [InlineData("\"notes\":[\"not\"]", "\"notes\":[null]")]
    public void Bad_data_is_rejected(string from, string to) => Assert.Throws<FormatException>(() => Parse(Change(from, to)));

    [Fact]
    public void File_of_another_drive_is_rejected()
    {
        var other = Drive with { Id = "deneme-x2" };
        var catalog = new ManualCatalog([Drive, other], new Dictionary<string, Func<string>> { [other.Id] = () => Manual });
        Assert.Throws<FormatException>(() => catalog.For(other));
    }

    [Fact]
    public void Basic_list_comes_from_profile()
    {
        var entry = Catalog(null).For(Drive);
        var m = entry.Manual;
        Assert.Equal(ManualStatus.BasicOnly, entry.Status);
        Assert.False(m.Complete);
        Assert.NotEmpty(m.Missing);
        Assert.Equal(["Rampa", "Komut"], m.Groups.Select(g => g.Name));
        var p = m.Groups[0].Parameters.Single();
        Assert.Equal(("01-20", "0 – 600", "10.0", "0x0114"), (p.Code, p.Range, p.Default, p.Address));
        Assert.Equal([TerminalSection.Control, TerminalSection.Communication], m.Terminals.Select(t => t.Section));
        Assert.Equal([RegisterSection.Command, RegisterSection.Fault, RegisterSection.Monitor], m.Registers.Select(r => r.Section));
        Assert.Empty(ManualValidator.Check(m, Drive));
    }

    [Fact]
    public void Every_embedded_drive_has_a_valid_list()
    {
        var drives = DriveCatalog.LoadEmbedded();
        var manuals = ManualCatalog.LoadEmbedded(drives);
        Assert.Empty(manuals.FileIds.Except(drives.Drives.Select(d => d.Id)));
        Assert.All(drives.Drives, d => Assert.Empty(ManualValidator.Check(manuals.For(d).Manual, d)));
    }

    [Theory]
    [InlineData("0120")]
    [InlineData("01-20")]
    [InlineData("01.20")]
    public void Code_separators_do_not_matter_and_code_match_is_first(string query) =>
        Assert.Equal("01-20", ManualSearch.Find(Parse(Manual), query)[0].Parameter.Code);

    [Theory]
    [InlineData("ışık", "00-01")]
    [InlineData("işik", "00-01")]
    [InlineData("HIZLANMA", "01-20")]
    [InlineData("SÜRESİ", "01-20")]
    [InlineData("ilgili", "00-20")]
    public void Search_ignores_turkish_letter_case(string query, string code) =>
        Assert.Equal(code, Assert.Single(ManualSearch.Find(Parse(Manual), query)).Parameter.Code);

    [Fact]
    public void Empty_query_returns_everything_and_unknown_nothing()
    {
        Assert.Equal(3, ManualSearch.Find(Parse(Manual), " ").Count);
        Assert.Empty(ManualSearch.Find(Parse(Manual), "bulunmaz"));
    }

    [Fact]
    public void Diagram_texts_do_not_overlap()
    {
        var diagram = Parse(Manual).Diagrams[0];
        var drawing = WiringDrawing.From(diagram);
        var boxes = drawing.Shapes.OfType<DrawLabel>().Select(l =>
        {
            var width = l.Text.Length * 7.0;
            var left = l.AlignRight ? l.X - width : l.X;
            return (l.Text, Left: left, Right: left + width, Top: l.Y - 7, Bottom: l.Y + 7);
        }).ToList();
        for (var i = 0; i < boxes.Count; i++)
        {
            var a = boxes[i];
            Assert.True(a.Left >= 0 && a.Right <= drawing.Width && a.Top >= 0 && a.Bottom <= drawing.Height, a.Text);
            foreach (var b in boxes.Skip(i + 1))
            {
                Assert.False(a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom, $"{a.Text} / {b.Text}");
            }
        }
        Assert.All(diagram.Rows, r => Assert.Contains(boxes, x => x.Text == r.From));
        Assert.Contains("<svg", drawing.ToSvg(), StringComparison.Ordinal);
    }

    [Fact]
    public void Diagram_without_title_and_notes_starts_at_first_row()
    {
        var diagram = Parse(Manual).Diagrams[0];
        var drawing = WiringDrawing.From(diagram with { Title = "", Notes = [] });
        Assert.Equal(16, drawing.Shapes.OfType<DrawLabel>().Min(l => l.Y));
        Assert.True(drawing.Height < WiringDrawing.From(diagram).Height);
    }
}
