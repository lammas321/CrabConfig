using CrabDevKit.Utilities;
using System;
using System.Collections.Generic;

namespace CrabConfig;

internal sealed class ModsWindow
{
    private static ModsWindow _instance;


    private readonly CrabWindow _window = CrabUi.CreateWindow();
    private readonly List<ConfigTab> _tabs = [];
    private readonly CrabButton _saveButton;
    private readonly CrabButton _undoButton;
    private readonly CrabButton _resetButton;


    private ConfigTab SelectedTab
        => _tabs.Find(tab => tab.Category == _window.SelectedCategory);


    internal static void Init()
    {
        CrabUi.MainMenuCreated += AddButton;
        CrabUi.PauseMenuCreated += AddButton;
    }

    private static void AddButton(CrabButtonMenu menu)
    {
        if (ConfigurableMod.FindAll().Count > 0)
            menu.AddButton("Mods", Place.After("Settings")).Pressed += Open;
    }

    private static void Open()
    {
        _instance ??= new();
        _instance.UpdateTabs();
        _instance._window.Open();
    }


    private ModsWindow()
    {
        _saveButton = AddFooterButton("Save config", tab => tab.Save());
        _undoButton = AddFooterButton("Undo changes", tab => tab.Undo());
        _resetButton = AddFooterButton("Reset to defaults", tab => tab.ResetToDefaults());
        _window.CategorySelected += UpdateFooter;
    }


    private CrabButton AddFooterButton(string text, Action<ConfigTab> press)
    {
        CrabButton button = _window.AddFooterButton(text);
        button.Pressed += () => press(SelectedTab);
        return button;
    }

    private void UpdateFooter()
    {
        ConfigTab tab = SelectedTab;
        if (tab == null)
            return;

        _saveButton.Button.interactable = tab.HasChanges;
        _undoButton.Button.interactable = tab.HasChanges;
        _resetButton.Button.interactable = !tab.HasDefaults;
    }

    private void UpdateTabs()
    {
        foreach (ConfigurableMod mod in ConfigurableMod.FindAll())
            (_tabs.Find(tab => tab.ModId == mod.Id) ?? AddTab(mod)).Update(mod);
    }

    private ConfigTab AddTab(ConfigurableMod mod)
    {
        string name = mod.Name;
        if (_tabs.Exists(tab => tab.Category.Name == name))
            name = $"{mod.Name} ({mod.Id})";

        ConfigTab added = new(mod.Id, _window.CreateCategory(name, FindPlace(name)));
        added.Changed += UpdateFooter;
        _tabs.Add(added);
        return added;
    }

    private Place FindPlace(string name)
    {
        ConfigTab next = null;
        foreach (ConfigTab tab in _tabs)
            if (IsBefore(name, tab) && (next == null || IsBefore(tab.Category.Name, next)))
                next = tab;

        if (next == null)
            return Place.Last;

        return Place.Before(next.Category.Name);
    }

    private static bool IsBefore(string name, ConfigTab tab)
        => StringComparer.OrdinalIgnoreCase.Compare(name, tab.Category.Name) < 0;
}